namespace Restaurants.Domain.Entities;

public class AuditLog
{
    public Guid Id { get; set; }
    public int? UserId { get; set; } 
    public string EntityName { get; set; } = default!;
    public string EntityId { get; set; } = default!;
    public string Action { get; set; } = default!;
    public DateTimeOffset Timestamp { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? ChangedColumns { get; set; }
}