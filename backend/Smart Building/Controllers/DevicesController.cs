
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;
using Smart_Building.Patterns.Behavioral.Command;
using System.Collections.Concurrent;

namespace Smart_Building.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Stores previous statuses for each device
        private static readonly ConcurrentDictionary<int, ConcurrentStack<string>>
            _statusHistory = new();

        public DevicesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/devices
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var devices = await _context.Devices
                .AsNoTracking()
                .Select(d => new
                {
                    d.Id,
                    d.RoomId,
                    RoomName = d.Room.Name,
                    d.TypeId,
                    TypeName = d.DeviceType.Name,
                    d.Vendor,
                    d.Serial,
                    d.Status
                })
                .ToListAsync();

            return Ok(devices);
        }

        // GET: api/devices/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var device = await _context.Devices
                .AsNoTracking()
                .Where(d => d.Id == id)
                .Select(d => new
                {
                    d.Id,
                    d.RoomId,
                    RoomName = d.Room.Name,
                    d.TypeId,
                    TypeName = d.DeviceType.Name,
                    d.Vendor,
                    d.Serial,
                    d.Status
                })
                .FirstOrDefaultAsync();

            if (device == null)
                return NotFound("Device not found.");

            return Ok(device);
        }

        // POST: api/devices
        [HttpPost]
        public async Task<IActionResult> Create(DeviceRequest request)
        {
            var error = await ValidateAsync(request);

            if (error != null)
                return BadRequest(error);

            var device = new Device
            {
                RoomId = request.RoomId,
                TypeId = request.TypeId,
                Vendor = request.Vendor.Trim(),
                Serial = request.Serial.Trim(),
                Status = string.IsNullOrWhiteSpace(request.Status)
                    ? "Off"
                    : request.Status.Trim()
            };

            _context.Devices.Add(device);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = device.Id }, new
            {
                device.Id,
                device.RoomId,
                device.TypeId,
                device.Vendor,
                device.Serial,
                device.Status
            });
        }

        // PUT: api/devices/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, DeviceRequest request)
        {
            var device = await _context.Devices.FindAsync(id);

            if (device == null)
                return NotFound("Device not found.");

            var error = await ValidateAsync(request);

            if (error != null)
                return BadRequest(error);

            device.RoomId = request.RoomId;
            device.TypeId = request.TypeId;
            device.Vendor = request.Vendor.Trim();
            device.Serial = request.Serial.Trim();

            device.Status = string.IsNullOrWhiteSpace(request.Status)
                ? device.Status
                : request.Status.Trim();

            await _context.SaveChangesAsync();

            return Ok(new
            {
                device.Id,
                device.RoomId,
                device.TypeId,
                device.Vendor,
                device.Serial,
                device.Status
            });
        }

        // POST: api/devices/5/on
        [HttpPost("{id}/on")]
        public async Task<IActionResult> TurnOn(int id)
        {
            return await ChangeStatus(id, "On");
        }

        // POST: api/devices/5/off
        [HttpPost("{id}/off")]
        public async Task<IActionResult> TurnOff(int id)
        {
            return await ChangeStatus(id, "Off");
        }

        // POST: api/devices/5/undo
        [HttpPost("{id}/undo")]
        public async Task<IActionResult> Undo(int id)
        {
            var device = await _context.Devices.FindAsync(id);

            if (device == null)
                return NotFound("Device not found.");

            if (!_statusHistory.TryGetValue(id, out var history) ||
                !history.TryPop(out var previousStatus))
            {
                return BadRequest("No previous status to undo.");
            }

            ICommand command = new TurnOnCommand(
                device,
                _context,
                previousStatus);

            command.Undo();

            return Ok(new
            {
                device.Id,
                device.Status,
                Message = "Last status change undone successfully."
            });
        }

        // DELETE: api/devices/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var device = await _context.Devices.FindAsync(id);

            if (device == null)
                return NotFound("Device not found.");

            var hasRelatedData =
                await _context.DeviceReadings.AnyAsync(r => r.DeviceId == id) ||
                await _context.Schedules.AnyAsync(s => s.DeviceId == id) ||
                await _context.Alerts.AnyAsync(a => a.DeviceId == id) ||
                await _context.AuditLogs.AnyAsync(a => a.DeviceId == id);

            if (hasRelatedData)
            {
                return BadRequest(
                    "Cannot delete a device that has readings, schedules, alerts or logs.");
            }

            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();

            _statusHistory.TryRemove(id, out _);

            return NoContent();
        }

        // Helper: change device status using Command Pattern
        private async Task<IActionResult> ChangeStatus(int id, string status)
        {
            var device = await _context.Devices.FindAsync(id);

            if (device == null)
                return NotFound("Device not found.");

            // Save the current status before changing it
            _statusHistory
                .GetOrAdd(id, _ => new ConcurrentStack<string>())
                .Push(device.Status);

            ICommand command;

            if (status == "On")
            {
                command = new TurnOnCommand(device, _context);
            }
            else
            {
                command = new TurnOffCommand(device, _context);
            }

            command.Execute();

            return Ok(new
            {
                device.Id,
                device.Status
            });
        }

        // Helper: validate the request
        private async Task<string?> ValidateAsync(DeviceRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Vendor))
                return "Vendor is required.";

            if (string.IsNullOrWhiteSpace(request.Serial))
                return "Serial is required.";

            var roomExists = await _context.Rooms
                .AnyAsync(r => r.Id == request.RoomId);

            if (!roomExists)
                return "Room was not found.";

            var typeExists = await _context.DeviceTypes
                .AnyAsync(t => t.Id == request.TypeId);

            if (!typeExists)
                return "Device type was not found.";

            return null;
        }
    }

    // Device DTO
    public class DeviceRequest
    {
        public int RoomId { get; set; }
        public int TypeId { get; set; }
        public string Vendor { get; set; } = string.Empty;
        public string Serial { get; set; } = string.Empty;
        public string? Status { get; set; }
    }
}
