
using Microsoft.AspNetCore.Mvc;
using Smart_Building.Services;

namespace Smart_Building.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnergyController : ControllerBase
{
    private readonly EnergyService _energyService;

    public EnergyController(EnergyService energyService)
    {
        _energyService = energyService;
    }

    // GET: api/energy/device/1?from=2026-12-01&to=2026-12-11
    [HttpGet("device/{deviceId}")]
    public async Task<IActionResult> GetDeviceConsumption(
        int deviceId,
        DateTime from,
        DateTime to)
    {
        if (from > to)
            return BadRequest("From date must be before To date.");

        var consumption = await _energyService
            .GetTotalConsumptionAsync(deviceId, from, to);

        return Ok(new
        {
            DeviceId = deviceId,
            From = from,
            To = to,
            TotalConsumption = consumption,
            Unit = "kWh"
        });
    }

    // GET: api/energy/building/1?from=2026-12-01&to=2026-12-11
    [HttpGet("building/{buildingId}")]
    public async Task<IActionResult> GetBuildingConsumption(
        int buildingId,
        DateTime from,
        DateTime to)
    {
        if (from > to)
            return BadRequest("From date must be before To date.");

        var consumption = await _energyService
            .GetBuildingConsumptionAsync(buildingId, from, to);

        return Ok(new
        {
            BuildingId = buildingId,
            From = from,
            To = to,
            TotalConsumption = consumption,
            Unit = "kWh"
        });
    }

    // GET: api/energy/latest/1
    [HttpGet("latest/{deviceId}")]
    public async Task<IActionResult> GetLatestReading(int deviceId)
    {
        var reading = await _energyService
            .GetLatestReadingAsync(deviceId);

        if (reading == null)
            return NotFound("No readings found for this device.");

        return Ok(reading);
    }
}
