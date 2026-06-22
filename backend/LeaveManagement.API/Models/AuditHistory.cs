namespace LeaveManagement.API.Models;

public class AuditHistory
{
    public int Id { get; set; }

    public int? PerformedByUserId { get; set; }

    public User? PerformedByUser { get; set; }

    public string Action { get; set; } = string.Empty;

    public string EntityType { get; set; } = string.Empty;

    public int? EntityId { get; set; }

    public string Details { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
        = DateTime.UtcNow;
}
