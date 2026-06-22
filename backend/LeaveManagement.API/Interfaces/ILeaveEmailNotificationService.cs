using LeaveManagement.API.Models;

namespace LeaveManagement.API.Interfaces;

public interface ILeaveEmailNotificationService
{
    Task NotifyLeaveSubmittedAsync(
        LeaveRequest request,
        User employee,
        LeaveType leaveType);

    Task NotifyLeaveApprovedAsync(
        LeaveRequest request,
        User employee,
        LeaveType leaveType,
        User approver);

    Task NotifyLeaveRejectedAsync(
        LeaveRequest request,
        User employee,
        LeaveType leaveType,
        User approver);
}
