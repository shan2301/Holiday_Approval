namespace LeaveManagement.API.DTOs;

public class CreateLeaveTypeDto
{
    public string Name { get; set; } = string.Empty;

    public int AllowedDays { get; set; }

    public bool IsActive { get; set; } = true;
}
