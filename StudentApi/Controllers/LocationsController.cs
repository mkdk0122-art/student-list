using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Models;
using StudentApi.Data;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LocationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("countries")]
        public async Task<ActionResult<IEnumerable<Country>>> GetCountries()
        {
            return await _context.Countries.ToListAsync();
        }

        [HttpGet("states/{countryId}")]
        public async Task<ActionResult<IEnumerable<State>>> GetStates(int countryId)
        {
            return await _context.States
                .Where(s => s.CountryId == countryId)
                .ToListAsync();
        }

        [HttpGet("cities/{stateId}")]
        public async Task<ActionResult<IEnumerable<City>>> GetCities(int stateId)
        {
            return await _context.Cities
                .Where(c => c.StateId == stateId)
                .ToListAsync();
        }
    }
}