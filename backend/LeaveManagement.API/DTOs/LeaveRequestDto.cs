namespace LeaveManagement.API.DTOs;

public class LeaveRequestDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string EmployeeName { get; set; } = "";

    public int? ManagerId { get; set; }

    public string ManagerName { get; set; } = "";

    public int DepartmentId { get; set; }

    public string DepartmentName { get; set; } = "";

    public int LeaveTypeId { get; set; }

    public string LeaveType { get; set; } = "";

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string Reason { get; set; } = "";

    public string Status { get; set; } = "";

    public bool RequiresHrApproval { get; set; }
}