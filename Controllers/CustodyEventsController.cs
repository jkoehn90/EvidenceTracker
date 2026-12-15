using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EvidenceTracker.Models;
using EvidenceTracker.Data;

[Route("api/[controller]")]
[ApiController]
public class CustodyEventsController : ControllerBase
{
    private readonly EvidenceDbContext _context;
    public CustodyEventsController(EvidenceDbContext context)
    {
        _context = context;
    }

    // GET: api/CustodyEvent
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustodyEvent>>> GetCustodyEvent()
    {
        return await _context.CustodyEvents.ToListAsync();
    }

    // GET: api/CustodyEvent/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CustodyEvent>> GetCustodyEvent(int id)
    {
        var custodyevent = await _context.CustodyEvents.FindAsync(id);

        if (custodyevent == null)
        {
            return NotFound();
        }

        return custodyevent;
    }

    // PUT: api/CustodyEvent/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCustodyEvent(int? id, CustodyEvent custodyevent)
    {
        if (id != custodyevent.Id)
        {
            return BadRequest();
        }

        _context.Entry(custodyevent).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CustodyEventExists(id))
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

    // POST: api/CustodyEvent
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<CustodyEvent>> PostCustodyEvent(CustodyEvent custodyevent)
    {
        _context.CustodyEvents.Add(custodyevent);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetCustodyEvent", new { id = custodyevent.Id }, custodyevent);
    }

    // DELETE: api/CustodyEvent/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustodyEvent(int? id)
    {
        var custodyevent = await _context.CustodyEvents.FindAsync(id);
        if (custodyevent == null)
        {
            return NotFound();
        }

        _context.CustodyEvents.Remove(custodyevent);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CustodyEventExists(int? id)
    {
        return _context.CustodyEvents.Any(e => e.Id == id);
    }
}
