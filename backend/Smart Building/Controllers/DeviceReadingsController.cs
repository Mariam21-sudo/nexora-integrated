using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;

namespace Smart_Building.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeviceReadingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public DeviceReadingsController(AppDbContext context)
    {
        _context = context;
    }

    // Add a new reading
    [HttpPost]
    public async Task<IActionResult> AddReading(DeviceReading reading)
    {
        var deviceExists = await _context.Devices
            .AnyAsync(d => d.Id == reading.DeviceId);

        if (!deviceExists)
            return NotFound("Device not found.");

        reading.Id = 0;
        reading.Device = null!;

        _context.DeviceReadings.Add(reading);
        await _context.SaveChangesAsync();

        return Ok(reading);
    }

    // Get readings for a specific device
    [HttpGet("{deviceId}")]
    public async Task<IActionResult> GetReadings(int deviceId)
    {
        var readings = await _context.DeviceReadings
            .Where(r => r.DeviceId == deviceId)
            .OrderBy(r => r.Ts)
            .Select(r => new
            {
                r.Id,
                r.DeviceId,
                r.Ts,
                r.Value,
                r.Unit
            })
            .ToListAsync();

        return Ok(readings);
    }
}
