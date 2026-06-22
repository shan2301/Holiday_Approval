namespace LeaveManagement.API.DTOs;

public class AuditHistoryDto
{
    public int Id { get; set; }

    public int? PerformedByUserId { get; set; }

    public string PerformedByName { get; set; } = string.Empty;

    public string Action { get; set; } = string.Empty;

    public string ActionLabel { get; set; } = string.Empty;

    public string EntityType { get; set; } = string.Empty;

    public int? EntityId { get; set; }

    public string Details { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
}
