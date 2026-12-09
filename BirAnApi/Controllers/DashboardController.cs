using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BirAnApi.Data;

namespace BirAnApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly BirAnContext _context;

        public DashboardController(BirAnContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var stats = new
            {
                TotalEvents = await _context.Events.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),
                TotalUsers = await _context.Users.CountAsync(),
                TotalRegistrations = await _context.Registrations.CountAsync(),
                TotalVenues = await _context.Venues.CountAsync(),
                TotalReviews = await _context.Reviews.CountAsync()
            };

            return Ok(stats);
        }
    }
}