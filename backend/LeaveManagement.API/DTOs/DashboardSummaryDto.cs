namespace LeaveManagement.API.DTOs;

public class DashboardSummaryDto
{
    public EmployeeDashboardDto Employee { get; set; } = new();

    public ManagerDashboardDto? Manager { get; set; }

    public AdminDashboardDto? Admin { get; set; }
}

public class EmployeeDashboardDto
{
    public int PendingLeaves { get; set; }

    public int ApprovedLeaves { get; set; }

    public int RejectedLeaves { get; set; }

    public int CancelledLeaves { get; set; }

    public IEnumerable<LeaveBalanceDto> LeaveBalances { get; set; }
        = [];
}

public class ManagerDashboardDto
{
    public int TeamSize { get; set; }

    public int PendingApprovals { get; set; }

    public int TeamOnLeaveToday { get; set; }
}

public class AdminDashboardDto
{
    public int TotalEmployees { get; set; }

    public int TotalPendingLeaves { get; set; }

    public IEnumerable<LeaveStatusCountDto> LeavesByStatus { get; set; }
        = [];

    public IEnumerable<DepartmentLeaveCountDto> LeavesByDepartment { get; set; }
        = [];

    public IEnumerable<LeaveTypeCountDto> ApprovedLeavesByType { get; set; }
        = [];
}

public class LeaveStatusCountDto
{
    public string Status { get; set; } = string.Empty;

    public int Count { get; set; }
}

public class DepartmentLeaveCountDto
{
    public string DepartmentName { get; set; } = string.Empty;

    public int ApprovedLeaveCount { get; set; }
}

public class LeaveTypeCountDto
{
    public string LeaveTypeName { get; set; } = string.Empty;

    public int Count { get; set; }
}
