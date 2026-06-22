namespace LeaveManagement.API.DTOs;

public class LeaveBalanceDto
{
    public int Id { get; set; }

    public int LeaveTypeId { get; set; }

    public string LeaveTypeName { get; set; } = string.Empty;

    public int AllowedDays { get; set; }

    public int RemainingDays { get; set; }
}
