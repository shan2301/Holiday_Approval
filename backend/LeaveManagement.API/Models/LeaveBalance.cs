namespace LeaveManagement.API.Models;

public class LeaveBalance
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int LeaveTypeId { get; set; }

    public LeaveType LeaveType { get; set; } = null!;

    public int RemainingDays { get; set; }
}
