using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services;

public class AttendanceCalendarService
    : IAttendanceCalendarService
{
    private readonly IGenericRepository<AttendanceCalendarEntry>
        _entryRepository;

    private readonly IGenericRepository<LeaveRequest>
        _leaveRequestRepository;

    private readonly IGenericRepository<LeaveType>
        _leaveTypeRepository;

    private readonly IGenericRepository<BankHoliday>
        _holidayRepository;

    private readonly IGenericRepository<User>
        _userRepository;

    private readonly IAuditService _auditService;

    public AttendanceCalendarService(
        IGenericRepository<AttendanceCalendarEntry> entryRepository,
        IGenericRepository<LeaveRequest> leaveRequestRepository,
        IGenericRepository<LeaveType> leaveTypeRepository,
        IGenericRepository<BankHoliday> holidayRepository,
        IGenericRepository<User> userRepository,
        IAuditService auditService)
    {
        _entryRepository = entryRepository;
        _leaveRequestRepository = leaveRequestRepository;
        _leaveTypeRepository = leaveTypeRepository;
        _holidayRepository = holidayRepository;
        _userRepository = userRepository;
        _auditService = auditService;
    }

    public async Task<IEnumerable<CalendarDayDto>>
        GetMyCalendarAsync(
            int userId,
            DateTime startDate,
            DateTime endDate)
    {
        ValidateDateRange(startDate, endDate);

        return await BuildCalendarAsync(
            [userId],
            startDate,
            endDate);
    }

    public async Task<IEnumerable<TeamCalendarDayDto>>
        GetTeamCalendarAsync(
            int managerId,
            DateTime startDate,
            DateTime endDate)
    {
        ValidateDateRange(startDate, endDate);

        var teamMembers =
            await _userRepository.FindAllAsync(
                x => x.ManagerId == managerId
                    && x.IsActive);

        var userIds = teamMembers
            .Select(x => x.Id)
            .Append(managerId)
            .Distinct()
            .ToList();

        return await BuildTeamCalendarAsync(
            userIds,
            startDate,
            endDate);
    }

    public async Task<IEnumerable<TeamCalendarDayDto>>
        GetAllCalendarAsync(
            DateTime startDate,
            DateTime endDate)
    {
        ValidateDateRange(startDate, endDate);

        var users =
            await _userRepository.FindAllAsync(
                x => x.IsActive);

        var userIds = users
            .Select(x => x.Id)
            .ToList();

        return await BuildTeamCalendarAsync(
            userIds,
            startDate,
            endDate);
    }

    public async Task MarkAttendanceAsync(
        MarkAttendanceDto dto,
        int recordedByUserId)
    {
        if (dto.Status != AttendanceStatus.Present
            && dto.Status != AttendanceStatus.Absent)
        {
            throw new Exception(
                "Only Present or Absent can be marked manually");
        }

        var user =
            await _userRepository.GetByIdAsync(dto.UserId)
            ?? throw new Exception("User not found");

        var date = dto.Date.Date;

        var existing =
            await _entryRepository.FindAsync(
                x => x.UserId == dto.UserId
                    && x.CalendarDate.Date == date);

        if (existing?.LeaveRequestId != null)
            throw new Exception(
                "Cannot manually mark attendance on a leave day");

        if (existing != null)
        {
            existing.Status = dto.Status;
            existing.Notes = dto.Notes;

            _entryRepository.Update(existing);
        }
        else
        {
            await _entryRepository.AddAsync(
                new AttendanceCalendarEntry
                {
                    UserId = dto.UserId,
                    CalendarDate = date,
                    Status = dto.Status,
                    Notes = dto.Notes
                });
        }

        await _entryRepository.SaveAsync();

        await _auditService.LogAsync(
            AuditActions.AttendanceMarked,
            nameof(AttendanceCalendarEntry),
            user.Id,
            $"Marked {user.Email} as {dto.Status} on {date:yyyy-MM-dd}",
            recordedByUserId);
    }

    public async Task SyncApprovedLeaveAsync(
        int leaveRequestId)
    {
        var request =
            await _leaveRequestRepository.GetByIdAsync(
                leaveRequestId)
            ?? throw new Exception(
                "Leave request not found");

        await RemoveLeaveEntriesAsync(leaveRequestId);

        for (var date = request.StartDate.Date;
             date <= request.EndDate.Date;
             date = date.AddDays(1))
        {
            var existing =
                await _entryRepository.FindAsync(
                    x => x.UserId == request.UserId
                        && x.CalendarDate.Date == date);

            if (existing != null)
                _entryRepository.Delete(existing);

            await _entryRepository.AddAsync(
                new AttendanceCalendarEntry
                {
                    UserId = request.UserId,
                    CalendarDate = date,
                    Status = AttendanceStatus.OnLeave,
                    LeaveRequestId = request.Id
                });
        }

        await _entryRepository.SaveAsync();
    }

    public async Task RemoveLeaveEntriesAsync(
        int leaveRequestId)
    {
        var entries =
            await _entryRepository.FindAllAsync(
                x => x.LeaveRequestId == leaveRequestId);

        foreach (var entry in entries)
            _entryRepository.Delete(entry);

        if (entries.Any())
            await _entryRepository.SaveAsync();
    }

    private async Task<IEnumerable<CalendarDayDto>>
        BuildCalendarAsync(
            IEnumerable<int> userIds,
            DateTime startDate,
            DateTime endDate)
    {
        var userId = userIds.First();
        var teamCalendar = await BuildTeamCalendarAsync(
            [userId],
            startDate,
            endDate);

        return teamCalendar.Select(x =>
            new CalendarDayDto
            {
                Date = x.Date,
                Status = x.Status,
                LeaveTypeName = x.LeaveTypeName,
                HolidayName = x.HolidayName,
                Notes = x.Notes
            });
    }

    private async Task<IEnumerable<TeamCalendarDayDto>>
        BuildTeamCalendarAsync(
            IEnumerable<int> userIds,
            DateTime startDate,
            DateTime endDate)
    {
        var userIdList = userIds.ToList();
        var start = startDate.Date;
        var end = endDate.Date;

        var users =
            await _userRepository.GetAllAsync();

        var userLookup = users
            .Where(x => userIdList.Contains(x.Id))
            .ToDictionary(
                x => x.Id,
                x => $"{x.FirstName} {x.LastName}");

        var entries =
            await _entryRepository.FindAllAsync(
                x => userIdList.Contains(x.UserId)
                    && x.CalendarDate.Date >= start
                    && x.CalendarDate.Date <= end);

        var leaves =
            await _leaveRequestRepository.FindAllAsync(
                x => userIdList.Contains(x.UserId)
                    && x.EndDate.Date >= start
                    && x.StartDate.Date <= end
                    && (x.Status == LeaveStatus.Pending
                        || x.Status == LeaveStatus.Approved));

        var leaveTypes =
            await _leaveTypeRepository.GetAllAsync();

        var leaveTypeLookup = leaveTypes.ToDictionary(
            x => x.Id,
            x => x.Name);

        var holidays =
            await _holidayRepository.FindAllAsync(
                x => x.HolidayDate.Date >= start
                    && x.HolidayDate.Date <= end);

        var holidayLookup = holidays.ToDictionary(
            x => x.HolidayDate.Date,
            x => x.HolidayName);

        var manualEntries = entries
            .Where(x => x.LeaveRequestId == null)
            .GroupBy(x => (x.UserId, x.CalendarDate.Date))
            .ToDictionary(
                x => x.Key,
                x => x.First());

        var leaveEntries = entries
            .Where(x => x.LeaveRequestId != null)
            .GroupBy(x => (x.UserId, x.CalendarDate.Date))
            .ToDictionary(
                x => x.Key,
                x => x.First());

        var result = new List<TeamCalendarDayDto>();

        foreach (var userId in userIdList)
        {
            var userLeaves = leaves
                .Where(x => x.UserId == userId)
                .ToList();

            for (var date = start;
                 date <= end;
                 date = date.AddDays(1))
            {
                var day = ResolveDayStatus(
                    userId,
                    date,
                    userLeaves,
                    leaveTypeLookup,
                    holidayLookup,
                    manualEntries,
                    leaveEntries);

                day.UserId = userId;
                day.EmployeeName = userLookup.GetValueOrDefault(
                    userId,
                    "Unknown");

                result.Add(day);
            }
        }

        return result
            .OrderBy(x => x.Date)
            .ThenBy(x => x.EmployeeName);
    }

    private static TeamCalendarDayDto ResolveDayStatus(
        int userId,
        DateTime date,
        IEnumerable<LeaveRequest> userLeaves,
        Dictionary<int, string> leaveTypeLookup,
        Dictionary<DateTime, string> holidayLookup,
        Dictionary<(int UserId, DateTime Date), AttendanceCalendarEntry>
            manualEntries,
        Dictionary<(int UserId, DateTime Date), AttendanceCalendarEntry>
            leaveEntries)
    {
        if (holidayLookup.TryGetValue(date, out var holidayName))
        {
            return new TeamCalendarDayDto
            {
                Date = date,
                Status = AttendanceStatus.Holiday,
                HolidayName = holidayName
            };
        }

        if (date.DayOfWeek is DayOfWeek.Saturday
            or DayOfWeek.Sunday)
        {
            return new TeamCalendarDayDto
            {
                Date = date,
                Status = AttendanceStatus.Weekend
            };
        }

        if (leaveEntries.TryGetValue(
                (userId, date),
                out _))
        {
            var leave = userLeaves.FirstOrDefault(
                x => x.Status == LeaveStatus.Approved
                    && date >= x.StartDate.Date
                    && date <= x.EndDate.Date);

            return new TeamCalendarDayDto
            {
                Date = date,
                Status = AttendanceStatus.OnLeave,
                LeaveTypeName = leave != null
                    ? leaveTypeLookup.GetValueOrDefault(
                        leave.LeaveTypeId,
                        string.Empty)
                    : null
            };
        }

        var pendingLeave = userLeaves.FirstOrDefault(
            x => x.Status == LeaveStatus.Pending
                && date >= x.StartDate.Date
                && date <= x.EndDate.Date);

        if (pendingLeave != null)
        {
            return new TeamCalendarDayDto
            {
                Date = date,
                Status = AttendanceStatus.PendingLeave,
                LeaveTypeName = leaveTypeLookup.GetValueOrDefault(
                    pendingLeave.LeaveTypeId,
                    string.Empty)
            };
        }

        if (manualEntries.TryGetValue(
                (userId, date),
                out var manual))
        {
            return new TeamCalendarDayDto
            {
                Date = date,
                Status = manual.Status,
                Notes = manual.Notes
            };
        }

        return new TeamCalendarDayDto
        {
            Date = date,
            Status = AttendanceStatus.Present
        };
    }

    private static void ValidateDateRange(
        DateTime startDate,
        DateTime endDate)
    {
        if (endDate.Date < startDate.Date)
            throw new Exception(
                "End date cannot be before start date");

        var dayCount =
            (endDate.Date - startDate.Date).Days + 1;

        if (dayCount > 93)
            throw new Exception(
                "Date range cannot exceed 93 days");
    }
}
