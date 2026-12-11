using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;

namespace Smart_Building.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoomsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/rooms
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _context.Rooms
                .AsNoTracking()
                .Select(r => new
                {
                    r.Id,
                    r.FloorId,
                    r.Name,
                    r.Type,
                    r.Capacity
                })
                .ToListAsync();

            return Ok(rooms);
        }

        // GET: api/rooms/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var room = await _context.Rooms
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new
                {
                    r.Id,
                    r.FloorId,
                    r.Name,
                    r.Type,
                    r.Capacity,
                    Devices = r.Devices.Select(d => new
                    {
                        d.Id,
                        d.Vendor,
                        d.Serial,
                        d.Status
                    })
                })
                .FirstOrDefaultAsync();

            if (room == null)
                return NotFound("Room not found.");

            return Ok(room);
        }

        // POST: api/rooms
        [HttpPost]
        public async Task<IActionResult> Create(RoomRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Room name is required.");

            if (request.Capacity < 0)
                return BadRequest("Capacity cannot be negative.");

            var floorExists = await _context.Floors
                .AnyAsync(f => f.Id == request.FloorId);

            if (!floorExists)
                return BadRequest("Floor was not found.");

            var room = new Room
            {
                FloorId = request.FloorId,
                Name = request.Name.Trim(),
                Type = request.Type?.Trim() ?? string.Empty,
                Capacity = request.Capacity
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = room.Id }, new
            {
                room.Id,
                room.FloorId,
                room.Name,
                room.Type,
                room.Capacity
            });
        }

        // PUT: api/rooms/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, RoomRequest request)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound("Room not found.");

            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Room name is required.");

            if (request.Capacity < 0)
                return BadRequest("Capacity cannot be negative.");

            var floorExists = await _context.Floors
                .AnyAsync(f => f.Id == request.FloorId);

            if (!floorExists)
                return BadRequest("Floor was not found.");

            room.FloorId = request.FloorId;
            room.Name = request.Name.Trim();
            room.Type = request.Type?.Trim() ?? string.Empty;
            room.Capacity = request.Capacity;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                room.Id,
                room.FloorId,
                room.Name,
                room.Type,
                room.Capacity
            });
        }

        // DELETE: api/rooms/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _context.Rooms
                .Include(r => r.Devices)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
                return NotFound("Room not found.");

            if (room.Devices.Any())
                return BadRequest("Cannot delete a room that still has devices.");

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    // Room DTO (the data the client sends us)
    public class RoomRequest
    {
        public int FloorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Type { get; set; }
        public int Capacity { get; set; }
    }
}