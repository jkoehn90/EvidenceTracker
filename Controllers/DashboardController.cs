using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EvidenceTracker.Data;

[Route("api/[controller]")]
[ApiController]
public class DashboardController : ControllerBase
{
    private readonly EvidenceDbContext _context;

    public DashboardController(EvidenceDbContext context)
    {
        _context = context;
    }

    // GET: api/Dashboard
    [HttpGet]
    public async Task<ActionResult<List<DashboardRow>>> GetDashboard()
    {
        return await _context.Database
            .SqlQuery<DashboardRow>($"SELECT * FROM dbo.vw_CaseDashboard")
            .ToListAsync();
    }

    // GET: api/Dashboard/1/summary
    [HttpGet("{caseId}/summary")]
    public async Task<ActionResult<List<CaseSummaryRow>>> GetSummary(int caseId)
    {
        return await _context.Database
            .SqlQuery<CaseSummaryRow>($"EXEC dbo.usp_GetCaseSummary {caseId}")
            .ToListAsync();
    }
}

public class DashboardRow
{
    public int CaseId { get; set; }
    public string CaseNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public string CaseStatus { get; set; } = "";
    public int EvidenceCount { get; set; }
    public int InCustodyCount { get; set; }
}

public class CaseSummaryRow
{
    public int EvidenceItemId { get; set; }
    public string Description { get; set; } = "";
    public string? FromPerson { get; set; }
    public string? ToPerson { get; set; }
    public string? Reason { get; set; }
    public DateTime? OccurredAt { get; set; }
}