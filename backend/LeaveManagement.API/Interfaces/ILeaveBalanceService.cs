using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Interfaces;

public interface ILeaveBalanceService
{
    Task<IEnumerable<LeaveBalanceDto>>
        GetMyBalancesAsync(int userId);

    Task InitializeBalancesForUserAsync(
        int userId);

    Task InitializeBalancesForLeaveTypeAsync(
        int leaveTypeId,
        int allowedDays);

    Task SyncBalancesForLeaveTypeAsync(
        int leaveTypeId,
        int oldAllowedDays,
        int newAllowedDays);
}
