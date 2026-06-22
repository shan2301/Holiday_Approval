namespace LeaveManagement.API.Models;

public class LeaveType
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int AllowedDays { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<LeaveRequest>? LeaveRequests { get; set; }

    public ICollection<LeaveBalance> LeaveBalances { get; set; }
        = new List<LeaveBalance>();
}
