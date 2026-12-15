namespace EvidenceTracker.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string EntityName { get; set; } = "";
        public string EntityId { get; set; } = "";
        public string Action { get; set; } = "";
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
        public string? Details { get; set; }
    }
}
