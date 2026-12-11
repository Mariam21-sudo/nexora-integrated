
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;

namespace Smart_Building.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FloorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FloorsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Floors
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var floors = await _context.Floors
                .Include(f => f.Building)
                .ToListAsync();

            return Ok(floors);
        }

        // GET: api/Floors/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var floor = await _context.Floors
                .Include(f => f.Building)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (floor == null)
                return NotFound();

            return Ok(floor);
        }

        // POST: api/Floors
        [HttpPost]
        public async Task<IActionResult> Create(Floor floor)
        {
            var buildingExists = await _context.Buildings
                .AnyAsync(b => b.Id == floor.BuildingId);

            if (!buildingExists)
                return BadRequest("Building does not exist.");

            floor.Id = 0;

            _context.Floors.Add(floor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = floor.Id },
                floor);
        }

        // PUT: api/Floors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Floor updatedFloor)
        {
            var floor = await _context.Floors.FindAsync(id);

            if (floor == null)
                return NotFound();

            var buildingExists = await _context.Buildings
                .AnyAsync(b => b.Id == updatedFloor.BuildingId);

            if (!buildingExists)
                return BadRequest("Building does not exist.");

            floor.BuildingId = updatedFloor.BuildingId;
            floor.Name = updatedFloor.Name;
            floor.Level = updatedFloor.Level;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Floors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var floor = await _context.Floors
                .Include(f => f.Rooms)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (floor == null)
                return NotFound();

            if (floor.Rooms.Any())
                return BadRequest("Cannot delete a floor that contains rooms.");

            _context.Floors.Remove(floor);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
