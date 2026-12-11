
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;

namespace Smart_Building.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlertsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlertsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/alerts
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var alerts = await _context.Alerts
                .Include(a => a.Device)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new
                {
                    a.Id,
                    a.DeviceId,
                    DeviceSerial = a.Device.Serial,
                    a.Severity,
                    a.Message,
                    a.Status,
                    a.CreatedAt
                })
                .ToListAsync();

            return Ok(alerts);
        }

        // GET: api/alerts/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var alert = await _context.Alerts
                .Include(a => a.Device)
                .Where(a => a.Id == id)
                .Select(a => new
                {
                    a.Id,
                    a.DeviceId,
                    DeviceSerial = a.Device.Serial,
                    a.Severity,
                    a.Message,
                    a.Status,
                    a.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (alert == null)
                return NotFound("Alert not found.");

            return Ok(alert);
        }

        // PUT: api/alerts/5/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] string status)
        {
            if (status != "Open" && status != "Closed")
                return BadRequest("Status must be Open or Closed.");

            var alert = await _context.Alerts.FindAsync(id);

            if (alert == null)
                return NotFound("Alert not found.");

            alert.Status = status;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Alert status updated successfully.",
                alert.Id,
                alert.Status
            });
        }
    }
}
