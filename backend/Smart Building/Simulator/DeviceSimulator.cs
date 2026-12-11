
using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;
using Smart_Building.Patterns.Behavioral.Observer;

namespace Smart_Building.Simulator;

public class DeviceSimulator : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly SensorHub _hub;
    private readonly Random _random = new();

    public DeviceSimulator(
        IServiceScopeFactory scopeFactory,
        SensorHub hub)
    {
        _scopeFactory = scopeFactory;
        _hub = hub;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                var devices = await context.Devices
                    .Include(d => d.DeviceType)
                    .Where(d => d.Status == "On")
                    .ToListAsync(stoppingToken);

                var readings = new List<DeviceReading>();

                foreach (var device in devices)
                {
                    string category = device.DeviceType.Category;

                    decimal value;
                    string unit;

                    switch (category)
                    {
                        case "Lighting":
                        case "Climate":
                        case "Meter":
                            value = Math.Round(
                                (decimal)(_random.NextDouble() * 11.5 + 0.5),
                                2);
                            unit = "kWh";
                            break;

                        case "Sensor":
                            value = _random.Next(0, 2);
                            unit = "presence";
                            break;

                        default:
                            continue;
                    }

                    var reading = new DeviceReading
                    {
                        DeviceId = device.Id,
                        Ts = DateTime.UtcNow,
                        Value = value,
                        Unit = unit
                    };

                    readings.Add(reading);
                }

                if (readings.Count > 0)
                {
                    context.DeviceReadings.AddRange(readings);

                    await context.SaveChangesAsync(stoppingToken);

                    foreach (var reading in readings)
                    {
                        _hub.Notify(reading);
                    }
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Simulator error: " + ex.Message);
            }

            try
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(60),
                    stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }
}
