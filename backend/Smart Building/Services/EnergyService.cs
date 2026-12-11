
using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;

namespace Smart_Building.Services;

public class EnergyService
{
    private readonly AppDbContext _context;

    public EnergyService(AppDbContext context)
    {
        _context = context;
    }

    // Total consumption for a specific device
    public async Task<decimal> GetTotalConsumptionAsync(
        int deviceId,
        DateTime from,
        DateTime to)
    {
        if (from > to)
            throw new ArgumentException("From date must be before To date.");

        return await _context.DeviceReadings
            .Where(r => r.DeviceId == deviceId
                     && r.Ts >= from
                     && r.Ts <= to
                     && r.Unit == "kWh")
            .SumAsync(r => r.Value);
    }

    // Total consumption for a specific building only
    public async Task<decimal> GetBuildingConsumptionAsync(
        int buildingId,
        DateTime from,
        DateTime to)
    {
        if (from > to)
            throw new ArgumentException("From date must be before To date.");

        return await _context.DeviceReadings
            .Where(r => r.Device.Room.Floor.BuildingId == buildingId
                     && r.Ts >= from
                     && r.Ts <= to
                     && r.Unit == "kWh")
            .SumAsync(r => r.Value);
    }

    // Get latest reading for a device
    public async Task<DeviceReading?> GetLatestReadingAsync(int deviceId)
    {
        return await _context.DeviceReadings
            .Where(r => r.DeviceId == deviceId)
            .OrderByDescending(r => r.Ts)
            .FirstOrDefaultAsync();
    }
}
