using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EvidenceTracker.Models;
using EvidenceTracker.Data;

[Route("api/[controller]")]
[ApiController]
public class CasesController : ControllerBase
{
    private readonly EvidenceDbContext _context;

    public CasesController(EvidenceDbContext context)
    {
        _context = context;
    }

    // GET: api/Cases
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Case>>> GetCases()
    {
        return await _context.Cases.ToListAsync();
    }

    // GET: api/Cases/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Case>> GetCase(int id)
    {
        var caseItem = await _context.Cases.FindAsync(id);

        if (caseItem == null)
        {
            return NotFound();
        }

        return caseItem;
    }

    // PUT: api/Cases/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCase(int id, Case caseItem)
    {
        if (id != caseItem.ID)
        {
            return BadRequest();
        }

        var existing = await _context.Cases.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        // Copies values onto the tracked row; EF flags only the properties that differ
        _context.Entry(existing).CurrentValues.SetValues(caseItem);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/Cases
    [HttpPost]
    public async Task<ActionResult<Case>> PostCase(Case caseItem)
    {
        _context.Cases.Add(caseItem);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCase), new { id = caseItem.ID }, caseItem);
    }

    // DELETE: api/Cases/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCase(int id)
    {
        var caseItem = await _context.Cases.FindAsync(id);
        if (caseItem == null)
        {
            return NotFound();
        }

        _context.Cases.Remove(caseItem);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}