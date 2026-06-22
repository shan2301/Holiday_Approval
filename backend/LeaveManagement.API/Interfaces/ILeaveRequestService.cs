using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Interfaces;

public interface ILeaveRequestService
{
    Task<LeaveRequestDto> CreateAsync(
        int userId,
        CreateLeaveRequestDto dto);

    Task<IEnumerable<LeaveRequestDto>>
        GetMyLeavesAsync(int userId);

    Task<IEnumerable<LeaveRequestDto>>
        GetTeamLeavesAsync(int managerId);

    Task<IEnumerable<LeaveRequestDto>>
        GetAllLeavesAsync();

    Task<IEnumerable<LeaveRequestDto>>
        GetPendingLeavesAsync(
            int userId,
            IEnumerable<string> roles);

    Task ApproveAsync(
        int requestId,
        int approverId,
        IEnumerable<string> roles);

    Task RejectAsync(
        int requestId,
        int approverId,
        IEnumerable<string> roles);

    Task CancelAsync(
        int requestId,
        int userId);
}
