
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;

namespace Smart_Building.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BuildingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Buildings
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var buildings = await _context.Buildings
                .Select(b => new
                {
                    b.Id,
                    b.Name,
                    b.Address
                })
                .ToListAsync();

            return Ok(buildings);
        }

        // GET: api/Buildings/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var building = await _context.Buildings
                .Where(b => b.Id == id)
                .Select(b => new
                {
                    b.Id,
                    b.Name,
                    b.Address,
                    Floors = b.Floors.Select(f => new
                    {
                        f.Id,
                        f.Name,
                        f.Level
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (building == null)
                return NotFound();

            return Ok(building);
        }

        // POST: api/Buildings
        [HttpPost]
        public async Task<IActionResult> Create(Building building)
        {
            if (string.IsNullOrWhiteSpace(building.Name))
                return BadRequest("Building name is required.");

            building.Id = 0;

            _context.Buildings.Add(building);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = building.Id },
                building);
        }

        // PUT: api/Buildings/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Building updatedBuilding)
        {
            var building = await _context.Buildings.FindAsync(id);

            if (building == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(updatedBuilding.Name))
                return BadRequest("Building name is required.");

            building.Name = updatedBuilding.Name;
            building.Address = updatedBuilding.Address;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Buildings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var building = await _context.Buildings
                .Include(b => b.Floors)
                .Include(b => b.Reports)
                .Include(b => b.Predictions)
                .Include(b => b.BuildingScores)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (building == null)
                return NotFound();

            if (building.Floors.Any() ||
                building.Reports.Any() ||
                building.Predictions.Any() ||
                building.BuildingScores.Any())
            {
                return BadRequest("Cannot delete a building that has related records.");
            }

            _context.Buildings.Remove(building);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
