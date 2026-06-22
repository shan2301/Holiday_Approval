using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services;

public class DashboardService : IDashboardService
{
    private readonly IGenericRepository<LeaveRequest>
        _leaveRequestRepository;

    private readonly IGenericRepository<LeaveBalance>
        _balanceRepository;

    private readonly IGenericRepository<LeaveType>
        _leaveTypeRepository;

    private readonly IGenericRepository<User>
        _userRepository;

    private readonly IGenericRepository<Department>
        _departmentRepository;

    private readonly ILeaveBalanceService
        _leaveBalanceService;

    public DashboardService(
        IGenericRepository<LeaveRequest> leaveRequestRepository,
        IGenericRepository<LeaveBalance> balanceRepository,
        IGenericRepository<LeaveType> leaveTypeRepository,
        IGenericRepository<User> userRepository,
        IGenericRepository<Department> departmentRepository,
        ILeaveBalanceService leaveBalanceService)
    {
        _leaveRequestRepository = leaveRequestRepository;
        _balanceRepository = balanceRepository;
        _leaveTypeRepository = leaveTypeRepository;
        _userRepository = userRepository;
        _departmentRepository = departmentRepository;
        _leaveBalanceService = leaveBalanceService;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(
        int userId,
        IEnumerable<string> roles)
    {
        var roleSet = roles.ToHashSet(
            StringComparer.OrdinalIgnoreCase);

        var summary = new DashboardSummaryDto
        {
            Employee = await BuildEmployeeSummaryAsync(userId)
        };

        if (roleSet.Contains("Manager")
            || roleSet.Contains("HRAdmin"))
        {
            summary.Manager =
                await BuildManagerSummaryAsync(userId);
        }

        if (roleSet.Contains("HRAdmin"))
        {
            summary.Admin = await BuildAdminSummaryAsync();
        }

        return summary;
    }

    public async Task<IEnumerable<LeaveUtilizationDto>>
        GetUtilizationAsync()
    {
        var balances =
            await _balanceRepository.GetAllAsync();

        var leaveTypes =
            await _leaveTypeRepository.GetAllAsync();

        var typeLookup = leaveTypes.ToDictionary(
            x => x.Id,
            x => x);

        return balances
            .GroupBy(x => x.LeaveTypeId)
            .Select(group =>
            {
                var leaveType = typeLookup[group.Key];
                var remaining = group.Sum(x => x.RemainingDays);
                var allocated =
                    group.Count() * leaveType.AllowedDays;

                return new LeaveUtilizationDto
                {
                    LeaveTypeName = leaveType.Name,
                    TotalAllocatedDays = allocated,
                    TotalRemainingDays = remaining,
                    TotalUsedDays = allocated - remaining
                };
            })
            .OrderBy(x => x.LeaveTypeName);
    }

    public async Task<ReportingDashboardDto> GetReportsAsync()
    {
        var users =
            await _userRepository.FindAllAsync(
                x => x.IsActive);

        var allLeaves =
            (await _leaveRequestRepository.GetAllAsync())
            .ToList();

        var departments =
            await _departmentRepository.GetAllAsync();

        var leaveTypes =
            await _leaveTypeRepository.GetAllAsync();

        var departmentLookup = departments.ToDictionary(
            x => x.Id,
            x => x.Name);

        var userDepartmentLookup = users.ToDictionary(
            x => x.Id,
            x => x.DepartmentId);

        var leaveTypeLookup = leaveTypes.ToDictionary(
            x => x.Id,
            x => x.Name);

        var approved = allLeaves.Count(
            x => x.Status == LeaveStatus.Approved);

        var rejected = allLeaves.Count(
            x => x.Status == LeaveStatus.Rejected);

        var pending = allLeaves.Count(
            x => x.Status == LeaveStatus.Pending);

        var decided = approved + rejected;

        var approvalRate = decided == 0
            ? 0
            : Math.Round(
                (decimal)approved / decided * 100,
                1);

        var startMonth = new DateTime(
            DateTime.UtcNow.Year,
            DateTime.UtcNow.Month,
            1).AddMonths(-11);

        var leavesByMonth = Enumerable
            .Range(0, 12)
            .Select(offset =>
            {
                var month = startMonth.AddMonths(offset);

                return new ChartCountDto
                {
                    Label = month.ToString("MMM yyyy"),
                    Count = allLeaves.Count(x =>
                        x.CreatedDate.Year == month.Year
                        && x.CreatedDate.Month == month.Month)
                };
            });

        var leavesByDepartment = allLeaves
            .GroupBy(x =>
                userDepartmentLookup.GetValueOrDefault(
                    x.UserId,
                    0))
            .Select(x =>
                new ChartCountDto
                {
                    Label = departmentLookup.GetValueOrDefault(
                        x.Key,
                        "Unknown"),
                    Count = x.Count()
                })
            .OrderBy(x => x.Label);

        var leavesByType = allLeaves
            .GroupBy(x => x.LeaveTypeId)
            .Select(x =>
                new ChartCountDto
                {
                    Label = leaveTypeLookup.GetValueOrDefault(
                        x.Key,
                        "Unknown"),
                    Count = x.Count()
                })
            .OrderByDescending(x => x.Count);

        return new ReportingDashboardDto
        {
            TotalEmployees = users.Count(),
            PendingRequests = pending,
            ApprovedRequests = approved,
            RejectedRequests = rejected,
            ApprovalRate = approvalRate,
            LeavesByMonth = leavesByMonth,
            LeavesByDepartment = leavesByDepartment,
            LeavesByType = leavesByType
        };
    }

    public async Task<IEnumerable<UpcomingLeaveDto>>
        GetUpcomingLeavesAsync(
            int userId,
            IEnumerable<string> roles,
            int days = 30)
    {
        var today = DateTime.UtcNow.Date;
        var endDate = today.AddDays(days);

        var requests = await GetScopedLeaveRequestsAsync(
            userId,
            roles);

        var leaveTypes =
            await _leaveTypeRepository.GetAllAsync();

        var users = await _userRepository.GetAllAsync();

        var typeLookup = leaveTypes.ToDictionary(
            x => x.Id,
            x => x.Name);

        var userLookup = users.ToDictionary(
            x => x.Id,
            x => $"{x.FirstName} {x.LastName}");

        return requests
            .Where(x =>
                x.Status == LeaveStatus.Approved
                || x.Status == LeaveStatus.Pending)
            .Where(x =>
                x.EndDate.Date >= today
                && x.StartDate.Date <= endDate)
            .OrderBy(x => x.StartDate)
            .Select(x =>
                new UpcomingLeaveDto
                {
                    Id = x.Id,
                    EmployeeName = userLookup.GetValueOrDefault(
                        x.UserId,
                        "Unknown"),
                    LeaveTypeName = typeLookup.GetValueOrDefault(
                        x.LeaveTypeId,
                        string.Empty),
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    Status = x.Status
                });
    }

    private async Task<EmployeeDashboardDto>
        BuildEmployeeSummaryAsync(int userId)
    {
        var myLeaves =
            await _leaveRequestRepository.FindAllAsync(
                x => x.UserId == userId);

        var balances =
            await _leaveBalanceService
                .GetMyBalancesAsync(userId);

        return new EmployeeDashboardDto
        {
            PendingLeaves = CountByStatus(
                myLeaves,
                LeaveStatus.Pending),
            ApprovedLeaves = CountByStatus(
                myLeaves,
                LeaveStatus.Approved),
            RejectedLeaves = CountByStatus(
                myLeaves,
                LeaveStatus.Rejected),
            CancelledLeaves = CountByStatus(
                myLeaves,
                LeaveStatus.Cancelled),
            LeaveBalances = balances
        };
    }

    private async Task<ManagerDashboardDto>
        BuildManagerSummaryAsync(int managerId)
    {
        var teamMembers =
            await _userRepository.FindAllAsync(
                x => x.ManagerId == managerId
                    && x.IsActive);

        var teamIds = teamMembers
            .Select(x => x.Id)
            .ToHashSet();

        if (teamIds.Count == 0)
        {
            return new ManagerDashboardDto();
        }

        var teamLeaves =
            await _leaveRequestRepository.FindAllAsync(
                x => teamIds.Contains(x.UserId));

        var today = DateTime.UtcNow.Date;

        return new ManagerDashboardDto
        {
            TeamSize = teamIds.Count,
            PendingApprovals = teamLeaves.Count(
                x => x.Status == LeaveStatus.Pending
                    && !x.RequiresHrApproval),
            TeamOnLeaveToday = teamLeaves.Count(
                x => x.Status == LeaveStatus.Approved
                    && x.StartDate.Date <= today
                    && x.EndDate.Date >= today)
        };
    }

    private async Task<AdminDashboardDto>
        BuildAdminSummaryAsync()
    {
        var users =
            await _userRepository.FindAllAsync(
                x => x.IsActive);

        var allLeaves =
            await _leaveRequestRepository.GetAllAsync();

        var departments =
            await _departmentRepository.GetAllAsync();

        var leaveTypes =
            await _leaveTypeRepository.GetAllAsync();

        var departmentLookup = departments.ToDictionary(
            x => x.Id,
            x => x.Name);

        var userDepartmentLookup = users.ToDictionary(
            x => x.Id,
            x => x.DepartmentId);

        var leaveTypeLookup = leaveTypes.ToDictionary(
            x => x.Id,
            x => x.Name);

        var approvedLeaves = allLeaves
            .Where(x => x.Status == LeaveStatus.Approved)
            .ToList();

        return new AdminDashboardDto
        {
            TotalEmployees = users.Count(),
            TotalPendingLeaves = allLeaves.Count(
                x => x.Status == LeaveStatus.Pending),
            LeavesByStatus = allLeaves
                .GroupBy(x => x.Status)
                .Select(x =>
                    new LeaveStatusCountDto
                    {
                        Status = x.Key,
                        Count = x.Count()
                    })
                .OrderBy(x => x.Status),
            LeavesByDepartment = approvedLeaves
                .GroupBy(x =>
                    userDepartmentLookup.GetValueOrDefault(
                        x.UserId,
                        0))
                .Select(x =>
                    new DepartmentLeaveCountDto
                    {
                        DepartmentName = departmentLookup
                            .GetValueOrDefault(
                                x.Key,
                                "Unknown"),
                        ApprovedLeaveCount = x.Count()
                    })
                .OrderBy(x => x.DepartmentName),
            ApprovedLeavesByType = approvedLeaves
                .GroupBy(x => x.LeaveTypeId)
                .Select(x =>
                    new LeaveTypeCountDto
                    {
                        LeaveTypeName = leaveTypeLookup
                            .GetValueOrDefault(
                                x.Key,
                                "Unknown"),
                        Count = x.Count()
                    })
                .OrderBy(x => x.LeaveTypeName)
        };
    }

    private async Task<IEnumerable<LeaveRequest>>
        GetScopedLeaveRequestsAsync(
            int userId,
            IEnumerable<string> roles)
    {
        var roleSet = roles.ToHashSet(
            StringComparer.OrdinalIgnoreCase);

        if (roleSet.Contains("HRAdmin"))
        {
            return await _leaveRequestRepository
                .GetAllAsync();
        }

        if (roleSet.Contains("Manager"))
        {
            var teamMembers =
                await _userRepository.FindAllAsync(
                    x => x.ManagerId == userId);

            var teamIds = teamMembers
                .Select(x => x.Id)
                .Append(userId)
                .ToHashSet();

            return await _leaveRequestRepository
                .FindAllAsync(
                    x => teamIds.Contains(x.UserId));
        }

        return await _leaveRequestRepository
            .FindAllAsync(x => x.UserId == userId);
    }

    private static int CountByStatus(
        IEnumerable<LeaveRequest> leaves,
        string status)
    {
        return leaves.Count(x => x.Status == status);
    }
}
