using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(
        int userId,
        IEnumerable<string> roles);

    Task<IEnumerable<LeaveUtilizationDto>>
        GetUtilizationAsync();

    Task<IEnumerable<UpcomingLeaveDto>>
        GetUpcomingLeavesAsync(
            int userId,
            IEnumerable<string> roles,
            int days = 30);

    Task<ReportingDashboardDto> GetReportsAsync();
}
