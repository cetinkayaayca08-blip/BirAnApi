using BirAnApi.Data;
using BirAnApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BirAnApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly BirAnContext _context;

        public EventsController(BirAnContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetEvents([FromQuery] int? categoryId, [FromQuery] string? search)
        {
            var query = _context.Events.Include(e => e.Category).AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(e => e.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.Title.Contains(search) || e.Location.Contains(search));

            var result = await query
                .OrderBy(e => e.EventDate)
                .Select(e => new
                {
                    e.EventId,
                    e.Title,
                    e.Description,
                    e.Location,
                    e.EventDate,
                    e.Capacity,
                    e.CurrentParticipants,
                    e.ImageUrl,
                    e.CategoryId,
                    CategoryName = e.Category != null ? e.Category.CategoryName : "Genel"
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Event>> GetEvent(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return ev;
        }

        [HttpPost]
        public async Task<ActionResult<Event>> CreateEvent(Event newEvent)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == newEvent.CategoryId);
            if (!categoryExists)
                return BadRequest("Geçersiz CategoryId. Önce bu ID'ye sahip bir kategori oluşturmalısın.");

            newEvent.EventId = 0;
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetEvent), new { id = newEvent.EventId }, newEvent);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, Event updatedEvent)
        {
            var existing = await _context.Events.FindAsync(id);
            if (existing == null) return NotFound();

            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == updatedEvent.CategoryId);
            if (!categoryExists)
                return BadRequest("Geçersiz CategoryId.");

            existing.Title = updatedEvent.Title;
            existing.Description = updatedEvent.Description;
            existing.Location = updatedEvent.Location;
            existing.EventDate = updatedEvent.EventDate;
            existing.Capacity = updatedEvent.Capacity;
            existing.CurrentParticipants = updatedEvent.CurrentParticipants;
            existing.ImageUrl = updatedEvent.ImageUrl;
            existing.CategoryId = updatedEvent.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id}/join")]
        public async Task<IActionResult> JoinEvent(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();
            if (ev.CurrentParticipants >= ev.Capacity)
                return BadRequest("Kontenjan dolu.");

            ev.CurrentParticipants++;
            await _context.SaveChangesAsync();
            return Ok(new { ev.EventId, ev.CurrentParticipants });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}