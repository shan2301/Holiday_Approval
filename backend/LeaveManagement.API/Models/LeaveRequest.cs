namespace LeaveManagement.API.Models;

public class LeaveRequest
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int LeaveTypeId { get; set; }

    public LeaveType LeaveType { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string Reason { get; set; } = string.Empty;

    public string Status { get; set; } = LeaveStatus.Pending;

    public bool RequiresHrApproval { get; set; }

    public int? ApprovedById { get; set; }

    public User? ApprovedBy { get; set; }

    public DateTime CreatedDate { get; set; }
        = DateTime.UtcNow;

    public DateTime? ApprovedDate { get; set; }
}
