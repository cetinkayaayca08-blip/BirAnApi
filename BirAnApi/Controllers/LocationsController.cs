using BirAnApi.Data;
using BirAnApi.DTOs;
using BirAnApi.Models;
using BirAnApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BirAnApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly BirAnContext _context;
        private readonly IRepository<City> _cityRepository;

        public LocationsController(BirAnContext context, IRepository<City> cityRepository)
        {
            _context = context;
            _cityRepository = cityRepository;
        }

        [HttpGet("cities")]
        public async Task<IActionResult> GetCities()
        {
            return Ok(await _cityRepository.GetAllAsync());
        }
        [HttpPost("cities")]
        public async Task<IActionResult> AddCity([FromBody] CityCreateDto dto)
        {
            var city = new City
            {
                CityName = dto.CityName,
                PlateCode = dto.PlateCode
            };

            await _cityRepository.AddAsync(city);
            await _cityRepository.SaveChangesAsync();
            return Ok(city);
        }
        [HttpGet("cities/{cityId}/venues")]
        public async Task<IActionResult> GetVenuesByCity(int cityId)
        {
            var venues = await _context.Venues
                .Where(v => v.CityId == cityId)
                .ToListAsync();
            return Ok(venues);
        }

        [HttpPost("venues")]
        public async Task<IActionResult> AddVenue([FromBody] Venue venue)
        {
            _context.Venues.Add(venue);
            await _context.SaveChangesAsync();
            return Ok(venue);
        }

        [HttpDelete("cities/{id}")]
        public async Task<IActionResult> DeleteCity(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null)
            {
                return NotFound(new { message = "Şehir bulunamadı." });
            }

            _context.Cities.Remove(city);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Şehir silindi.", deletedId = id });
        }
    }
}
