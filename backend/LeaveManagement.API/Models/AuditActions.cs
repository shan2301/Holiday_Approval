namespace LeaveManagement.API.Models;

public static class AuditActions
{
    public const string UserCreated = "UserCreated";

    public const string ManagerAssigned = "ManagerAssigned";

    public const string LeaveApplied = "LeaveApplied";

    public const string LeaveApproved = "LeaveApproved";

    public const string LeaveRejected = "LeaveRejected";

    public const string LeaveCancelled = "LeaveCancelled";

    public const string LeaveTypeCreated = "LeaveTypeCreated";

    public const string LeaveTypeUpdated = "LeaveTypeUpdated";

    public const string LeaveTypeDeactivated = "LeaveTypeDeactivated";

    public const string BankHolidayCreated = "BankHolidayCreated";

    public const string BankHolidayUpdated = "BankHolidayUpdated";

    public const string BankHolidayDeleted = "BankHolidayDeleted";

    public const string AttendanceMarked = "AttendanceMarked";
}
