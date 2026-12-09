using BirAnApi.Data;
using BirAnApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BirAnApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly BirAnContext _context;

        public ReviewsController(BirAnContext context)
        {
            _context = context;
        }

        // 1. GET: api/Reviews
        [HttpGet]
        public async Task<IActionResult> GetReviews()
        {
            var items = await _context.Reviews.ToListAsync();
            return Ok(items);
        }

        // 2. GET: api/Reviews/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReview(int id)
        {
            var item = await _context.Reviews.FindAsync(id);
            if (item == null)
                return NotFound(new { message = "Yorum bulunamadı." });

            return Ok(item);
        }

        // 3. POST: api/Reviews
        [HttpPost]
        public async Task<IActionResult> CreateReview([FromBody] Review model)
        {
            _context.Reviews.Add(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetReview), new { id = model.Id }, model);
        }

        // 4. PUT: api/Reviews/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReview(int id, [FromBody] Review model)
        {
            var existing = await _context.Reviews.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Yorum bulunamadı." });

            model.Id = existing.Id;
            _context.Entry(existing).CurrentValues.SetValues(model);
            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // 5. DELETE: api/Reviews/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var item = await _context.Reviews.FindAsync(id);
            if (item == null)
                return NotFound(new { message = "Yorum bulunamadı." });

            _context.Reviews.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Yorum silindi.", deletedId = id });
        }
    }
}