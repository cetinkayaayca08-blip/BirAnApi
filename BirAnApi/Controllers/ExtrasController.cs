using BirAnApi.Data;
using BirAnApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BirAnApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExtrasController : ControllerBase
    {
        private readonly BirAnContext _context;

        public ExtrasController(BirAnContext context)
        {
            _context = context;
        }

        // 1. GET: api/Extras
        [HttpGet]
        public async Task<IActionResult> GetExtras()
        {
            var items = await _context.Notifications.ToListAsync();
            return Ok(items);
        }

        // 2. GET: api/Extras/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExtra(int id)
        {
            var item = await _context.Notifications.FindAsync(id);
            if (item == null)
                return NotFound(new { message = "Kayıt bulunamadı." });

            return Ok(item);
        }

        // 3. POST: api/Extras
        [HttpPost]
        public async Task<IActionResult> CreateExtra([FromBody] Notification model)
        {
            _context.Notifications.Add(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetExtra), new { id = model.Id }, model);
        }

        // 4. PUT: api/Extras/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExtra(int id, [FromBody] Notification model)
        {
            var existing = await _context.Notifications.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Kayıt bulunamadı." });

            model.Id = existing.Id;
            _context.Entry(existing).CurrentValues.SetValues(model);
            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // 5. DELETE: api/Extras/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExtra(int id)
        {
            var item = await _context.Notifications.FindAsync(id);
            if (item == null)
                return NotFound(new { message = "Kayıt bulunamadı." });

            _context.Notifications.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Kayıt silindi.", deletedId = id });
        }
    }
}