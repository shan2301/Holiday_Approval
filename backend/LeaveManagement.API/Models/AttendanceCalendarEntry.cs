namespace LeaveManagement.API.Models;

public class AttendanceCalendarEntry
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public DateTime CalendarDate { get; set; }

    public string Status { get; set; } = AttendanceStatus.Present;

    public int? LeaveRequestId { get; set; }

    public LeaveRequest? LeaveRequest { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedDate { get; set; }
        = DateTime.UtcNow;
}
