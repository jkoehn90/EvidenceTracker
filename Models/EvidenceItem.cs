namespace EvidenceTracker.Models
{
    public class EvidenceItem
    {
        public int Id { get; set; }
        public int CaseId { get; set; }
        public string Description { get; set; } = "";
        public string Status { get; set; } = "In Custody";
        public DateTime IntakeAt { get; set; } = DateTime.UtcNow;
        public Case? Case { get; set; }
        public List<CustodyEvent> CustodyEvents { get; set; } = new();
    }
}
