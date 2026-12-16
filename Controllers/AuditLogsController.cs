using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EvidenceTracker.Models;
using EvidenceTracker.Data;

[Route("api/[controller]")]
[ApiController]
public class AuditLogsController : ControllerBase
{
    private readonly EvidenceDbContext _context;

    public AuditLogsController(EvidenceDbContext context)
    {
        _context = context;
    }

    // GET: api/AuditLogs (most recent 100)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuditLog>>> GetAuditLogs()
    {
        return await _context.AuditLogs
            .OrderByDescending(a => a.ChangedAt)
            .Take(100)
            .ToListAsync();
    }
}