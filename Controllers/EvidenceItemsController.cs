using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EvidenceTracker.Models;
using EvidenceTracker.Data;

[Route("api/[controller]")]
[ApiController]
public class EvidenceItemsController : ControllerBase
{
    private readonly EvidenceDbContext _context;
    public EvidenceItemsController(EvidenceDbContext context)
    {
        _context = context;
    }

    // GET: api/EvidenceItem
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EvidenceItem>>> GetEvidenceItem()
    {
        return await _context.EvidenceItems.ToListAsync();
    }

    // GET: api/EvidenceItem/5
    [HttpGet("{id}")]
    public async Task<ActionResult<EvidenceItem>> GetEvidenceItem(int id)
    {
        var evidenceitem = await _context.EvidenceItems.FindAsync(id);

        if (evidenceitem == null)
        {
            return NotFound();
        }

        return evidenceitem;
    }

    // PUT: api/EvidenceItem/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEvidenceItem(int? id, EvidenceItem evidenceitem)
    {
        if (id != evidenceitem.Id)
        {
            return BadRequest();
        }

        _context.Entry(evidenceitem).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EvidenceItemExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/EvidenceItem
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<EvidenceItem>> PostEvidenceItem(EvidenceItem evidenceitem)
    {
        _context.EvidenceItems.Add(evidenceitem);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetEvidenceItem", new { id = evidenceitem.Id }, evidenceitem);
    }

    // DELETE: api/EvidenceItem/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEvidenceItem(int? id)
    {
        var evidenceitem = await _context.EvidenceItems.FindAsync(id);
        if (evidenceitem == null)
        {
            return NotFound();
        }

        _context.EvidenceItems.Remove(evidenceitem);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EvidenceItemExists(int? id)
    {
        return _context.EvidenceItems.Any(e => e.Id == id);
    }
}
