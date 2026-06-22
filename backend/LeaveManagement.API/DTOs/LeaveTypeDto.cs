namespace LeaveManagement.API.DTOs;

public class LeaveTypeDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int AllowedDays { get; set; }

    public bool IsActive { get; set; }

    public int TotalRequests { get; set; }

    public int ApprovedRequests { get; set; }

    public int UsedDays { get; set; }

    public int TotalAllocatedDays { get; set; }

    public int TotalRemainingDays { get; set; }
}
