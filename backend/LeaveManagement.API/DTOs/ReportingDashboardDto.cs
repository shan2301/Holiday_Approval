namespace LeaveManagement.API.DTOs;

public class ReportingDashboardDto
{
    public int TotalEmployees { get; set; }

    public int PendingRequests { get; set; }

    public int ApprovedRequests { get; set; }

    public int RejectedRequests { get; set; }

    public decimal ApprovalRate { get; set; }

    public IEnumerable<ChartCountDto> LeavesByMonth { get; set; }
        = [];

    public IEnumerable<ChartCountDto> LeavesByDepartment { get; set; }
        = [];

    public IEnumerable<ChartCountDto> LeavesByType { get; set; }
        = [];
}

public class ChartCountDto
{
    public string Label { get; set; } = string.Empty;

    public int Count { get; set; }
}
