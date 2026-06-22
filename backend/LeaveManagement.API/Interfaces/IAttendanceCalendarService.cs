using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Interfaces;

public interface IAttendanceCalendarService
{
    Task<IEnumerable<CalendarDayDto>> GetMyCalendarAsync(
        int userId,
        DateTime startDate,
        DateTime endDate);

    Task<IEnumerable<TeamCalendarDayDto>>
        GetTeamCalendarAsync(
            int managerId,
            DateTime startDate,
            DateTime endDate);

    Task<IEnumerable<TeamCalendarDayDto>>
        GetAllCalendarAsync(
            DateTime startDate,
            DateTime endDate);

    Task MarkAttendanceAsync(
        MarkAttendanceDto dto,
        int recordedByUserId);

    Task SyncApprovedLeaveAsync(
        int leaveRequestId);

    Task RemoveLeaveEntriesAsync(
        int leaveRequestId);
}
