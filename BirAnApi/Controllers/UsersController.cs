using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BirAnApi.Data;
using BirAnApi.DTOs;
using BirAnApi.Models;

namespace BirAnApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly BirAnContext _context;

        public UsersController(BirAnContext context)
        {
            _context = context;
        }

        // 1. GET: api/Users
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
                .Select(u => new { u.Id, u.FullName, u.Email, u.ProfileImageUrl, u.CreatedAt })
                .ToListAsync();
            return Ok(users);
        }

        // 2. POST: api/Users
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = dto.PasswordHash,
                ProfileImageUrl = dto.ProfileImageUrl,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.ProfileImageUrl,
                user.CreatedAt
            });
        }

        // 3. GET: api/Users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users
                .Where(u => u.Id == id)
                .Select(u => new { u.Id, u.FullName, u.Email, u.ProfileImageUrl, u.CreatedAt })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound(new { message = "Kullanıcı bulunamadı." });

            return Ok(user);
        }

        // 4. PUT: api/Users/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto updatedUser)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Kullanıcı bulunamadı." });

            user.FullName = updatedUser.FullName;
            user.Email = updatedUser.Email;

            if (updatedUser.ProfileImageUrl != null)
                user.ProfileImageUrl = updatedUser.ProfileImageUrl;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Kullanıcı güncellendi.", id = user.Id });
        }

        // 5. DELETE: api/Users/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Kullanıcı bulunamadı." });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Kullanıcı silindi.", deletedId = id });
        }
    }
}