using BirAnApi.Data;
using BirAnApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BirAnApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationsController : ControllerBase
    {
        private readonly BirAnContext _context;

        public RegistrationsController(BirAnContext context)
        {
            _context = context;
        }

        // 1. GET: api/Registrations
        [HttpGet]
        public async Task<IActionResult> GetRegistrations()
        {
            var items = await _context.Registrations.ToListAsync();
            return Ok(items);
        }

        // 2. GET: api/Registrations/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRegistration(int id)
        {
            var item = await _context.Registrations.FindAsync(id);
            if (item == null)
                return NotFound(new { message = "Kayıt bulunamadı." });

            return Ok(item);
        }

        // 3. POST: api/Registrations
        [HttpPost]
        public async Task<IActionResult> CreateRegistration([FromBody] Registration model)
        {
            _context.Registrations.Add(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetRegistration), new { id = model.Id }, model);
        }

        // 4. PUT: api/Registrations/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRegistration(int id, [FromBody] Registration model)
        {
            var existing = await _context.Registrations.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Kayıt bulunamadı." });

            model.Id = existing.Id;
            _context.Entry(existing).CurrentValues.SetValues(model);
            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // 5. DELETE: api/Registrations/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRegistration(int id)
        {
            var item = await _context.Registrations.FindAsync(id);
            if (item == null)
                return NotFound(new { message = "Kayıt bulunamadı." });

            _context.Registrations.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Kayıt silindi.", deletedId = id });
        }
    }
}