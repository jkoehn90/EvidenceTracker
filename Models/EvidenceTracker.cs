namespace EvidenceTracker.Models
{
    public class CustodyEvent
    {
        public int Id { get; set; }
        public int EvidenceItemId { get; set; }
        public string FromPerson { get; set; } = "";
        public string ToPerson { get; set; } = "";
        public string Reason { get; set; } = "";
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
        public EvidenceItem? EvidenceItem { get; set; }
    }
}
