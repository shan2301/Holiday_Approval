using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Interfaces;

public interface IAuditService
{
    Task LogAsync(
        string action,
        string entityType,
        int? entityId,
        string details,
        int? performedByUserId = null);

    Task<IEnumerable<AuditHistoryDto>> GetAllAsync();
}
