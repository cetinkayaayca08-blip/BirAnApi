using BirAnApi.Data;
using BirAnApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BirAnApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecommendationsController : ControllerBase
    {
        private readonly BirAnContext _context;

        public RecommendationsController(BirAnContext context)
        {
            _context = context;
        }

        // 1. GET: api/Recommendations
        [HttpGet]
        public async Task<IActionResult> GetRecommendations()
        {
            var events = await _context.Events.ToListAsync();
            return Ok(events);
        }

        // 2. GET: api/Recommendations/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRecommendation(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
                return NotFound(new { message = "Öneri kaydı bulunamadı." });

            return Ok(ev);
        }

        // 3. POST: api/Recommendations
        [HttpPost]
        public async Task<IActionResult> CreateRecommendation([FromBody] Event model)
        {
            _context.Events.Add(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetRecommendation), new { id = model.EventId }, model);
        }

        // 4. PUT: api/Recommendations/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRecommendation(int id, [FromBody] Event model)
        {
            var existing = await _context.Events.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Öneri kaydı bulunamadı." });

            model.EventId = existing.EventId;
            _context.Entry(existing).CurrentValues.SetValues(model);
            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // 5. DELETE: api/Recommendations/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecommendation(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
                return NotFound(new { message = "Öneri kaydı bulunamadı." });

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Öneri kaydı silindi.", deletedId = id });
        }
    }
}