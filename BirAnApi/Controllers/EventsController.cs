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
        public async Task<IActionResult> GetEvents([FromQuery] int? categoryId, [FromQuery] string? search)
        {
            try
            {
                var query = _context.Events
                    .AsNoTracking()
                    .Include(e => e.Category)
                    .AsQueryable();

                if (categoryId.HasValue)
                {
                    query = query.Where(e => e.CategoryId == categoryId.Value);
                }

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(e =>
                        (e.Title != null && e.Title.Contains(search)) ||
                        (e.Location != null && e.Location.Contains(search)));
                }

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
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Event>> GetEvent(int id)
        {
            try
            {
                var ev = await _context.Events
                    .AsNoTracking()
                    .Include(e => e.Category)
                    .FirstOrDefaultAsync(e => e.EventId == id);

                if (ev == null)
                    return NotFound();

                return Ok(ev);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Event>> CreateEvent(Event newEvent)
        {
            try
            {
                var categoryExists = await _context.Categories
                    .AnyAsync(c => c.CategoryId == newEvent.CategoryId);

                if (!categoryExists)
                    return BadRequest("Geçersiz CategoryId. Önce bu ID'ye sahip bir kategori oluşturmalısın.");

                newEvent.EventId = 0;
                if (newEvent.CurrentParticipants < 0)
                    newEvent.CurrentParticipants = 0;

                _context.Events.Add(newEvent);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetEvent), new { id = newEvent.EventId }, newEvent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, Event updateEvent)
        {
            try
            {
                var existing = await _context.Events.FindAsync(id);
                if (existing == null)
                    return NotFound();

                var categoryExists = await _context.Categories
                    .AnyAsync(c => c.CategoryId == updateEvent.CategoryId);

                if (!categoryExists)
                    return BadRequest("Geçersiz CategoryId.");

                existing.Title = updateEvent.Title;
                existing.Description = updateEvent.Description;
                existing.Location = updateEvent.Location;
                existing.EventDate = updateEvent.EventDate;
                existing.Capacity = updateEvent.Capacity;
                existing.CurrentParticipants = updateEvent.CurrentParticipants;
                existing.ImageUrl = updateEvent.ImageUrl;
                existing.CategoryId = updateEvent.CategoryId;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        [HttpPost("{id}/join")]
        public async Task<IActionResult> JoinEvent(int id)
        {
            try
            {
                var ev = await _context.Events.FindAsync(id);
                if (ev == null)
                    return NotFound();

                if (ev.CurrentParticipants >= ev.Capacity)
                    return BadRequest("Kontenjan dolu.");

                ev.CurrentParticipants++;
                await _context.SaveChangesAsync();

                return Ok(new { ev.EventId, ev.CurrentParticipants });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            try
            {
                var ev = await _context.Events.FindAsync(id);
                if (ev == null)
                    return NotFound();

                _context.Events.Remove(ev);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }
    }
}