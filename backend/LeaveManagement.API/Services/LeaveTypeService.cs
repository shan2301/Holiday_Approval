using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services;

public class LeaveTypeService : ILeaveTypeService
{
    private readonly IGenericRepository<LeaveType>
        _repository;

    private readonly IGenericRepository<LeaveRequest>
        _leaveRequestRepository;

    private readonly IGenericRepository<LeaveBalance>
        _balanceRepository;

    private readonly ILeaveBalanceService _leaveBalanceService;

    private readonly IAuditService _auditService;

    public LeaveTypeService(
        IGenericRepository<LeaveType> repository,
        IGenericRepository<LeaveRequest> leaveRequestRepository,
        IGenericRepository<LeaveBalance> balanceRepository,
        ILeaveBalanceService leaveBalanceService,
        IAuditService auditService)
    {
        _repository = repository;
        _leaveRequestRepository = leaveRequestRepository;
        _balanceRepository = balanceRepository;
        _leaveBalanceService = leaveBalanceService;
        _auditService = auditService;
    }

    public async Task<IEnumerable<LeaveTypeDto>>
        GetAllAsync()
    {
        var types = (await _repository.GetAllAsync())
            .OrderBy(x => x.Name)
            .ToList();

        var requests =
            (await _leaveRequestRepository.GetAllAsync())
            .ToList();

        var balances =
            (await _balanceRepository.GetAllAsync())
            .ToList();

        return types.Select(type =>
            MapToDto(
                type,
                requests,
                balances));
    }

    public async Task<LeaveTypeDto> CreateAsync(
        CreateLeaveTypeDto dto)
    {
        var name = dto.Name.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new Exception(
                "Leave type name is required");

        if (dto.AllowedDays < 0)
            throw new Exception(
                "Allowed days cannot be negative");

        if (await _repository.FindAsync(
                x => x.Name == name) != null)
        {
            throw new Exception(
                "Leave type already exists");
        }

        var leaveType = new LeaveType
        {
            Name = name,
            AllowedDays = dto.AllowedDays,
            IsActive = dto.IsActive
        };

        await _repository.AddAsync(leaveType);
        await _repository.SaveAsync();

        if (leaveType.IsActive)
        {
            await _leaveBalanceService
                .InitializeBalancesForLeaveTypeAsync(
                    leaveType.Id,
                    leaveType.AllowedDays);
        }

        await _auditService.LogAsync(
            AuditActions.LeaveTypeCreated,
            nameof(LeaveType),
            leaveType.Id,
            $"Created leave type {leaveType.Name} ({leaveType.AllowedDays} days)");

        return MapToDto(
            leaveType,
            [],
            []);
    }

    public async Task<LeaveTypeDto> UpdateAsync(
        int id,
        CreateLeaveTypeDto dto)
    {
        var leaveType =
            await _repository.GetByIdAsync(id)
            ?? throw new Exception(
                "Leave type not found");

        var name = dto.Name.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new Exception(
                "Leave type name is required");

        if (dto.AllowedDays < 0)
            throw new Exception(
                "Allowed days cannot be negative");

        var duplicate =
            await _repository.FindAsync(
                x => x.Name == name && x.Id != id);

        if (duplicate != null)
            throw new Exception(
                "Another leave type with this name already exists");

        var oldAllowedDays = leaveType.AllowedDays;
        var wasActive = leaveType.IsActive;

        leaveType.Name = name;
        leaveType.AllowedDays = dto.AllowedDays;
        leaveType.IsActive = dto.IsActive;

        _repository.Update(leaveType);
        await _repository.SaveAsync();

        await _leaveBalanceService
            .SyncBalancesForLeaveTypeAsync(
                leaveType.Id,
                oldAllowedDays,
                leaveType.AllowedDays);

        if (!wasActive && leaveType.IsActive)
        {
            await _leaveBalanceService
                .InitializeBalancesForLeaveTypeAsync(
                    leaveType.Id,
                    leaveType.AllowedDays);
        }

        await _auditService.LogAsync(
            AuditActions.LeaveTypeUpdated,
            nameof(LeaveType),
            leaveType.Id,
            $"Updated leave type {leaveType.Name} to {leaveType.AllowedDays} days");

        var requests =
            (await _leaveRequestRepository.GetAllAsync())
            .ToList();

        var balances =
            (await _balanceRepository.GetAllAsync())
            .ToList();

        return MapToDto(
            leaveType,
            requests,
            balances);
    }

    public async Task DeleteAsync(int id)
    {
        var leaveType =
            await _repository.GetByIdAsync(id)
            ?? throw new Exception(
                "Leave type not found");

        leaveType.IsActive = false;

        _repository.Update(leaveType);
        await _repository.SaveAsync();

        await _auditService.LogAsync(
            AuditActions.LeaveTypeDeactivated,
            nameof(LeaveType),
            leaveType.Id,
            $"Deactivated leave type {leaveType.Name}");
    }

    private static LeaveTypeDto MapToDto(
        LeaveType leaveType,
        IEnumerable<LeaveRequest> requests,
        IEnumerable<LeaveBalance> balances)
    {
        var typeRequests = requests
            .Where(x => x.LeaveTypeId == leaveType.Id)
            .ToList();

        var typeBalances = balances
            .Where(x => x.LeaveTypeId == leaveType.Id)
            .ToList();

        var approvedRequests = typeRequests
            .Where(x => x.Status == LeaveStatus.Approved)
            .ToList();

        var usedDays = approvedRequests.Sum(
            x => (x.EndDate.Date - x.StartDate.Date).Days + 1);

        return new LeaveTypeDto
        {
            Id = leaveType.Id,
            Name = leaveType.Name,
            AllowedDays = leaveType.AllowedDays,
            IsActive = leaveType.IsActive,
            TotalRequests = typeRequests.Count,
            ApprovedRequests = approvedRequests.Count,
            UsedDays = usedDays,
            TotalAllocatedDays = typeBalances.Count
                * leaveType.AllowedDays,
            TotalRemainingDays = typeBalances.Sum(
                x => x.RemainingDays)
        };
    }
}
