namespace LeaveManagement.API.DTOs;

public class LeaveUtilizationDto
{
    public string LeaveTypeName { get; set; } = string.Empty;

    public int TotalAllocatedDays { get; set; }

    public int TotalUsedDays { get; set; }

    public int TotalRemainingDays { get; set; }
}
