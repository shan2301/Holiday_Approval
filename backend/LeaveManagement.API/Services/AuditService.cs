using System.Security.Claims;
using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services;

public class AuditService : IAuditService
{
    private readonly IGenericRepository<AuditHistory>
        _repository;

    private readonly IGenericRepository<User>
        _userRepository;

    private readonly IHttpContextAccessor
        _httpContextAccessor;

    public AuditService(
        IGenericRepository<AuditHistory> repository,
        IGenericRepository<User> userRepository,
        IHttpContextAccessor httpContextAccessor)
    {
        _repository = repository;
        _userRepository = userRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogAsync(
        string action,
        string entityType,
        int? entityId,
        string details,
        int? performedByUserId = null)
    {
        var actorId =
            performedByUserId
            ?? GetCurrentUserId();

        var entry = new AuditHistory
        {
            PerformedByUserId = actorId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Details = details,
            CreatedDate = DateTime.UtcNow
        };

        await _repository.AddAsync(entry);
        await _repository.SaveAsync();
    }

    public async Task<IEnumerable<AuditHistoryDto>>
        GetAllAsync()
    {
        var entries =
            (await _repository.GetAllAsync())
            .OrderByDescending(x => x.CreatedDate);

        var users = await _userRepository.GetAllAsync();

        var userLookup = users.ToDictionary(
            x => x.Id,
            x => $"{x.FirstName} {x.LastName}");

        return entries.Select(x =>
            new AuditHistoryDto
            {
                Id = x.Id,
                PerformedByUserId = x.PerformedByUserId,
                PerformedByName = x.PerformedByUserId.HasValue
                    ? userLookup.GetValueOrDefault(
                        x.PerformedByUserId.Value,
                        "Unknown")
                    : "System",
                Action = x.Action,
                ActionLabel = ToActionLabel(x.Action),
                EntityType = x.EntityType,
                EntityId = x.EntityId,
                Details = x.Details,
                CreatedDate = x.CreatedDate
            });
    }

    private static string ToActionLabel(string action)
    {
        return action switch
        {
            AuditActions.LeaveApplied => "Created Leave",
            AuditActions.LeaveApproved => "Approved Leave",
            AuditActions.LeaveRejected => "Rejected Leave",
            AuditActions.LeaveCancelled => "Cancelled Leave",
            AuditActions.UserCreated => "Created User",
            AuditActions.ManagerAssigned => "Assigned Manager",
            AuditActions.LeaveTypeCreated => "Created Leave Type",
            AuditActions.LeaveTypeUpdated => "Updated Leave Type",
            AuditActions.LeaveTypeDeactivated => "Deactivated Leave Type",
            AuditActions.BankHolidayCreated => "Created Holiday",
            AuditActions.BankHolidayUpdated => "Updated Holiday",
            AuditActions.BankHolidayDeleted => "Deleted Holiday",
            AuditActions.AttendanceMarked => "Updated Attendance",
            _ => action
        };
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim =
            _httpContextAccessor.HttpContext?
                .User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

        if (int.TryParse(userIdClaim, out var userId))
            return userId;

        return null;
    }
}
