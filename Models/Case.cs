namespace EvidenceTracker.Models
{
    public class Case
    {
        public int ID { get; set; }
        public string CaseNumber { get; set; } = "";
        public string Title { get; set; } = "";
        public string Status { get; set; } = "Open";
        public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
        public List<EvidenceItem> EvidenceItems { get; set; } = new();
    }
}
