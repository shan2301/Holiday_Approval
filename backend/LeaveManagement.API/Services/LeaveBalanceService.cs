using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services;

public class LeaveBalanceService : ILeaveBalanceService
{
    private readonly IGenericRepository<LeaveBalance>
        _balanceRepository;

    private readonly IGenericRepository<LeaveType>
        _leaveTypeRepository;

    private readonly IGenericRepository<User>
        _userRepository;

    public LeaveBalanceService(
        IGenericRepository<LeaveBalance> balanceRepository,
        IGenericRepository<LeaveType> leaveTypeRepository,
        IGenericRepository<User> userRepository)
    {
        _balanceRepository = balanceRepository;
        _leaveTypeRepository = leaveTypeRepository;
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<LeaveBalanceDto>>
        GetMyBalancesAsync(int userId)
    {
        await InitializeBalancesForUserAsync(userId);

        var balances =
            await _balanceRepository.FindAllAsync(
                x => x.UserId == userId);

        var leaveTypes =
            await _leaveTypeRepository.GetAllAsync();

        var typeLookup = leaveTypes.ToDictionary(
            x => x.Id,
            x => x);

        return balances.Select(x =>
        {
            var leaveType = typeLookup.GetValueOrDefault(
                x.LeaveTypeId);

            return new LeaveBalanceDto
            {
                Id = x.Id,
                LeaveTypeId = x.LeaveTypeId,
                LeaveTypeName = leaveType?.Name
                    ?? string.Empty,
                AllowedDays = leaveType?.AllowedDays ?? 0,
                RemainingDays = x.RemainingDays
            };
        });
    }

    public async Task InitializeBalancesForUserAsync(
        int userId)
    {
        var leaveTypes =
            await _leaveTypeRepository.FindAllAsync(
                x => x.IsActive);

        foreach (var leaveType in leaveTypes)
        {
            var existing =
                await _balanceRepository.FindAsync(
                    x => x.UserId == userId
                        && x.LeaveTypeId == leaveType.Id);

            if (existing != null)
                continue;

            await _balanceRepository.AddAsync(
                new LeaveBalance
                {
                    UserId = userId,
                    LeaveTypeId = leaveType.Id,
                    RemainingDays = leaveType.AllowedDays
                });
        }

        await _balanceRepository.SaveAsync();
    }

    public async Task InitializeBalancesForLeaveTypeAsync(
        int leaveTypeId,
        int allowedDays)
    {
        var users =
            await _userRepository.FindAllAsync(
                x => x.IsActive);

        foreach (var user in users)
        {
            var existing =
                await _balanceRepository.FindAsync(
                    x => x.UserId == user.Id
                        && x.LeaveTypeId == leaveTypeId);

            if (existing != null)
                continue;

            await _balanceRepository.AddAsync(
                new LeaveBalance
                {
                    UserId = user.Id,
                    LeaveTypeId = leaveTypeId,
                    RemainingDays = allowedDays
                });
        }

        await _balanceRepository.SaveAsync();
    }

    public async Task SyncBalancesForLeaveTypeAsync(
        int leaveTypeId,
        int oldAllowedDays,
        int newAllowedDays)
    {
        if (oldAllowedDays == newAllowedDays)
            return;

        var difference = newAllowedDays - oldAllowedDays;

        var balances =
            await _balanceRepository.FindAllAsync(
                x => x.LeaveTypeId == leaveTypeId);

        foreach (var balance in balances)
        {
            balance.RemainingDays = Math.Clamp(
                balance.RemainingDays + difference,
                0,
                newAllowedDays);

            _balanceRepository.Update(balance);
        }

        await _balanceRepository.SaveAsync();
    }
}
