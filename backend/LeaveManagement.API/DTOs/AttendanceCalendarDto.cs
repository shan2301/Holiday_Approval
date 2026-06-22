namespace LeaveManagement.API.DTOs;

public class CalendarDayDto
{
    public DateTime Date { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? LeaveTypeName { get; set; }

    public string? HolidayName { get; set; }

    public string? Notes { get; set; }
}

public class TeamCalendarDayDto
{
    public int UserId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? LeaveTypeName { get; set; }

    public string? HolidayName { get; set; }

    public string? Notes { get; set; }
}

public class MarkAttendanceDto
{
    public int UserId { get; set; }

    public DateTime Date { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
