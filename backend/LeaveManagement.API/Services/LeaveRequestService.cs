using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services;

public class LeaveRequestService
    : ILeaveRequestService
{
    private readonly IGenericRepository<LeaveRequest>
        _repository;

    private readonly IGenericRepository<LeaveType>
        _leaveTypeRepository;

    private readonly IGenericRepository<LeaveBalance>
        _balanceRepository;

    private readonly IGenericRepository<User>
        _userRepository;

    private readonly IGenericRepository<Department>
        _departmentRepository;

    private readonly IAuditService _auditService;

    private readonly IAttendanceCalendarService
        _attendanceCalendarService;

    private readonly ILeaveEmailNotificationService
        _leaveEmailNotificationService;

    private readonly ILeaveBalanceService
        _leaveBalanceService;

    public LeaveRequestService(
        IGenericRepository<LeaveRequest> repository,
        IGenericRepository<LeaveType> leaveTypeRepository,
        IGenericRepository<LeaveBalance> balanceRepository,
        IGenericRepository<User> userRepository,
        IGenericRepository<Department> departmentRepository,
        IAuditService auditService,
        IAttendanceCalendarService attendanceCalendarService,
        ILeaveEmailNotificationService leaveEmailNotificationService,
        ILeaveBalanceService leaveBalanceService)
    {
        _repository = repository;
        _leaveTypeRepository = leaveTypeRepository;
        _balanceRepository = balanceRepository;
        _userRepository = userRepository;
        _departmentRepository = departmentRepository;
        _auditService = auditService;
        _attendanceCalendarService = attendanceCalendarService;
        _leaveEmailNotificationService = leaveEmailNotificationService;
        _leaveBalanceService = leaveBalanceService;
    }

    public async Task<LeaveRequestDto>
        CreateAsync(
            int userId,
            CreateLeaveRequestDto dto)
    {
        if (dto.EndDate < dto.StartDate)
            throw new Exception(
                "End date cannot be before start date");

        if (dto.StartDate.Date < DateTime.UtcNow.Date)
            throw new Exception(
                "Start date cannot be in the past");

        var leaveType =
            await _leaveTypeRepository.GetByIdAsync(
                dto.LeaveTypeId);

        if (leaveType == null || !leaveType.IsActive)
            throw new Exception(
                "Invalid leave type");

        var requestedDays = CalculateLeaveDays(
            dto.StartDate,
            dto.EndDate);

        if (requestedDays > leaveType.AllowedDays)
            throw new Exception(
                $"Maximum {leaveType.AllowedDays} days allowed for {leaveType.Name}");

        var existingLeaves =
            await _repository.FindAllAsync(
                x => x.UserId == userId);

        var activeLeaves = existingLeaves
            .Where(x => x.Status != LeaveStatus.Rejected
                && x.Status != LeaveStatus.Cancelled);

        var hasOverlap = activeLeaves.Any(x =>
            dto.StartDate.Date <= x.EndDate.Date
            && x.StartDate.Date <= dto.EndDate.Date);

        if (hasOverlap)
            throw new Exception(
                "Leave dates overlap with an existing request");

        await _leaveBalanceService
            .InitializeBalancesForUserAsync(userId);

        var balance =
            await _balanceRepository.FindAsync(
                x => x.UserId == userId
                    && x.LeaveTypeId == dto.LeaveTypeId);

        if (balance == null)
            throw new Exception(
                "Leave balance not configured for this leave type");

        var pendingDays = activeLeaves
            .Where(x => x.LeaveTypeId == dto.LeaveTypeId
                && x.Status == LeaveStatus.Pending)
            .Sum(x => CalculateLeaveDays(
                x.StartDate,
                x.EndDate));

        if (pendingDays + requestedDays > balance.RemainingDays)
            throw new Exception(
                "Insufficient leave balance");

        var user =
            await _userRepository.GetByIdAsync(userId)
            ?? throw new Exception("User not found");

        var request = new LeaveRequest
        {
            UserId = userId,
            LeaveTypeId = dto.LeaveTypeId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Reason = dto.Reason,
            Status = LeaveStatus.Pending,
            RequiresHrApproval =
                user.RoleId == RoleIds.Manager
        };

        await _repository.AddAsync(request);
        await _repository.SaveAsync();

        var workflowNote = request.RequiresHrApproval
            ? " (requires HR/Admin approval)"
            : string.Empty;

        await _auditService.LogAsync(
            AuditActions.LeaveApplied,
            nameof(LeaveRequest),
            request.Id,
            $"Applied {leaveType.Name} leave from {dto.StartDate:yyyy-MM-dd} to {dto.EndDate:yyyy-MM-dd}{workflowNote}",
            userId);

        await _leaveEmailNotificationService
            .NotifyLeaveSubmittedAsync(
                request,
                user,
                leaveType);

        return MapToDto(request);
    }

    public async Task<IEnumerable<LeaveRequestDto>>
        GetMyLeavesAsync(int userId)
    {
        var requests =
            await _repository.FindAllAsync(
                x => x.UserId == userId);

        return requests.Select(MapToDto);
    }

    public async Task<IEnumerable<LeaveRequestDto>>
        GetTeamLeavesAsync(int managerId)
    {
        var teamMembers =
            await _userRepository.FindAllAsync(
                x => x.ManagerId == managerId);

        var teamIds = teamMembers
            .Select(x => x.Id)
            .ToHashSet();

        var requests =
            await _repository.FindAllAsync(
                x => teamIds.Contains(x.UserId));

        return await MapToDtosAsync(requests);
    }

    public async Task<IEnumerable<LeaveRequestDto>>
        GetAllLeavesAsync()
    {
        var requests =
            await _repository.GetAllAsync();

        return await MapToDtosAsync(requests);
    }

    public async Task<IEnumerable<LeaveRequestDto>>
        GetPendingLeavesAsync(
            int userId,
            IEnumerable<string> roles)
    {
        var roleSet = roles.ToHashSet(
            StringComparer.OrdinalIgnoreCase);

        var pending =
            await _repository.FindAllAsync(
                x => x.Status == LeaveStatus.Pending);

        if (roleSet.Contains("HRAdmin"))
            return await MapToDtosAsync(pending);

        if (roleSet.Contains("Manager"))
        {
            var teamMembers =
                await _userRepository.FindAllAsync(
                    x => x.ManagerId == userId);

            var teamIds = teamMembers
                .Select(x => x.Id)
                .ToHashSet();

            var teamPending = pending
                .Where(x =>
                    teamIds.Contains(x.UserId)
                    && !x.RequiresHrApproval);

            return await MapToDtosAsync(teamPending);
        }

        return [];
    }

    public async Task ApproveAsync(
        int requestId,
        int approverId,
        IEnumerable<string> roles)
    {
        var request =
            await _repository.GetByIdAsync(requestId)
            ?? throw new Exception(
                "Leave request not found");

        if (request.Status != LeaveStatus.Pending)
            throw new Exception(
                "Only pending requests can be approved");

        await ValidateApproverAsync(
            request,
            approverId,
            roles);

        var requestedDays = CalculateLeaveDays(
            request.StartDate,
            request.EndDate);

        var balance =
            await _balanceRepository.FindAsync(
                x => x.UserId == request.UserId
                    && x.LeaveTypeId == request.LeaveTypeId)
            ?? throw new Exception(
                "Leave balance not found");

        if (requestedDays > balance.RemainingDays)
            throw new Exception(
                "Insufficient leave balance");

        balance.RemainingDays -= requestedDays;

        request.Status = LeaveStatus.Approved;
        request.ApprovedById = approverId;
        request.ApprovedDate = DateTime.UtcNow;

        _balanceRepository.Update(balance);
        _repository.Update(request);

        await _repository.SaveAsync();

        await _attendanceCalendarService
            .SyncApprovedLeaveAsync(request.Id);

        await _auditService.LogAsync(
            AuditActions.LeaveApproved,
            nameof(LeaveRequest),
            request.Id,
            $"Approved leave request for {requestedDays} day(s)",
            approverId);

        var employee =
            await _userRepository.GetByIdAsync(request.UserId);

        var leaveType =
            await _leaveTypeRepository.GetByIdAsync(
                request.LeaveTypeId);

        var approver =
            await _userRepository.GetByIdAsync(approverId);

        if (employee != null
            && leaveType != null
            && approver != null)
        {
            await _leaveEmailNotificationService
                .NotifyLeaveApprovedAsync(
                    request,
                    employee,
                    leaveType,
                    approver);
        }
    }

    public async Task RejectAsync(
        int requestId,
        int approverId,
        IEnumerable<string> roles)
    {
        var request =
            await _repository.GetByIdAsync(requestId)
            ?? throw new Exception(
                "Leave request not found");

        if (request.Status != LeaveStatus.Pending)
            throw new Exception(
                "Only pending requests can be rejected");

        await ValidateApproverAsync(
            request,
            approverId,
            roles);

        request.Status = LeaveStatus.Rejected;
        request.ApprovedById = approverId;
        request.ApprovedDate = DateTime.UtcNow;

        _repository.Update(request);
        await _repository.SaveAsync();

        await _attendanceCalendarService
            .RemoveLeaveEntriesAsync(request.Id);

        await _auditService.LogAsync(
            AuditActions.LeaveRejected,
            nameof(LeaveRequest),
            request.Id,
            "Rejected leave request",
            approverId);

        var employee =
            await _userRepository.GetByIdAsync(request.UserId);

        var leaveType =
            await _leaveTypeRepository.GetByIdAsync(
                request.LeaveTypeId);

        var approver =
            await _userRepository.GetByIdAsync(approverId);

        if (employee != null
            && leaveType != null
            && approver != null)
        {
            await _leaveEmailNotificationService
                .NotifyLeaveRejectedAsync(
                    request,
                    employee,
                    leaveType,
                    approver);
        }
    }

    public async Task CancelAsync(
        int requestId,
        int userId)
    {
        var request =
            await _repository.GetByIdAsync(requestId)
            ?? throw new Exception(
                "Leave request not found");

        if (request.UserId != userId)
            throw new Exception(
                "You can only cancel your own leave requests");

        if (request.Status != LeaveStatus.Pending)
            throw new Exception(
                "Only pending requests can be cancelled");

        request.Status = LeaveStatus.Cancelled;

        _repository.Update(request);
        await _repository.SaveAsync();

        await _attendanceCalendarService
            .RemoveLeaveEntriesAsync(request.Id);

        await _auditService.LogAsync(
            AuditActions.LeaveCancelled,
            nameof(LeaveRequest),
            request.Id,
            "Cancelled pending leave request",
            userId);
    }

    private static LeaveRequestDto MapToDto(
        LeaveRequest request)
    {
        return new LeaveRequestDto
        {
            Id = request.Id,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Reason = request.Reason,
            Status = request.Status,
            RequiresHrApproval = request.RequiresHrApproval
        };
    }

    private async Task<IEnumerable<LeaveRequestDto>>
        MapToDtosAsync(
            IEnumerable<LeaveRequest> requests)
    {
        var requestList = requests.ToList();

        if (!requestList.Any())
            return [];

        var users = await _userRepository.GetAllAsync();
        var leaveTypes =
            await _leaveTypeRepository.GetAllAsync();
        var departments =
            await _departmentRepository.GetAllAsync();

        var userById = users.ToDictionary(x => x.Id);

        var leaveTypeLookup = leaveTypes.ToDictionary(
            x => x.Id,
            x => x.Name);

        var departmentLookup = departments.ToDictionary(
            x => x.Id,
            x => x.Name);

        return requestList.Select(request =>
        {
            userById.TryGetValue(
                request.UserId,
                out var employee);

            User? manager = null;

            if (employee?.ManagerId != null)
            {
                userById.TryGetValue(
                    employee.ManagerId.Value,
                    out manager);
            }

            return new LeaveRequestDto
            {
                Id = request.Id,
                UserId = request.UserId,
                EmployeeName = employee != null
                    ? $"{employee.FirstName} {employee.LastName}"
                    : string.Empty,
                ManagerId = employee?.ManagerId,
                ManagerName = manager != null
                    ? $"{manager.FirstName} {manager.LastName}"
                    : string.Empty,
                DepartmentId = employee?.DepartmentId ?? 0,
                DepartmentName = employee != null
                    ? departmentLookup.GetValueOrDefault(
                        employee.DepartmentId,
                        string.Empty)
                    : string.Empty,
                LeaveTypeId = request.LeaveTypeId,
                LeaveType = leaveTypeLookup.GetValueOrDefault(
                    request.LeaveTypeId,
                    string.Empty),
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Reason = request.Reason,
                Status = request.Status,
                RequiresHrApproval =
                    request.RequiresHrApproval
            };
        });
    }

    private async Task ValidateApproverAsync(
        LeaveRequest request,
        int approverId,
        IEnumerable<string> roles)
    {
        if (request.UserId == approverId)
            throw new Exception(
                "You cannot approve or reject your own leave request");

        var roleSet = roles.ToHashSet(
            StringComparer.OrdinalIgnoreCase);

        var isHrAdmin = roleSet.Contains("HRAdmin");

        if (request.RequiresHrApproval)
        {
            if (!isHrAdmin)
                throw new Exception(
                    "Manager leave requests require HR/Admin approval");

            return;
        }

        if (isHrAdmin)
            return;

        if (!roleSet.Contains("Manager"))
            throw new Exception(
                "You are not authorized to approve this leave request");

        var requester =
            await _userRepository.GetByIdAsync(
                request.UserId)
            ?? throw new Exception(
                "Leave requester not found");

        if (requester.ManagerId != approverId)
            throw new Exception(
                "You can only approve leave requests for your team");
    }

    private static int CalculateLeaveDays(
        DateTime startDate,
        DateTime endDate)
    {
        return (endDate.Date - startDate.Date).Days + 1;
    }
}
