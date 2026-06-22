namespace LeaveManagement.API.DTOs;

public class UpcomingLeaveDto
{
    public int Id { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public string LeaveTypeName { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string Status { get; set; } = string.Empty;
}
