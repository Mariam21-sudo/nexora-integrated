
using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;
using Smart_Building.Patterns.Behavioral.ChainOfResponsibility;
using Smart_Building.Patterns.Behavioral.Observer;

namespace Smart_Building.Services;

public class AlertService : IObserver
{
    private const decimal HighConsumptionThreshold = 5m;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly AlertHandler _handlerChain;

    public AlertService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;

        var supervisor = new SupervisorHandler();
        supervisor.SetNext(new ManagerHandler());

        _handlerChain = supervisor;
    }

    public void Update(DeviceReading reading)
    {
        // Only energy readings can trigger consumption alerts
        if (reading.Unit != "kWh" ||
            reading.Value <= HighConsumptionThreshold)
        {
            return;
        }

        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        // Prevent duplicate open alerts for the same device
        bool hasOpenAlert = context.Alerts.Any(a =>
            a.DeviceId == reading.DeviceId &&
            a.Status == "Open");

        if (hasOpenAlert)
            return;

        string severity =
            reading.Value > HighConsumptionThreshold * 2
                ? "High"
                : "Medium";

        var alert = new Alert
        {
            DeviceId = reading.DeviceId,
            Severity = severity,
            Message = "High consumption detected: " +
                      reading.Value + " kWh",
            Status = "Open",
            CreatedAt = DateTime.UtcNow
        };

        string handledBy = _handlerChain.Handle(alert);

        Console.WriteLine(handledBy);

        context.Alerts.Add(alert);
        context.SaveChanges();
    }

    public List<Alert> GetOpenAlerts()
    {
        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        return context.Alerts
            .Where(a => a.Status == "Open")
            .OrderByDescending(a => a.CreatedAt)
            .ToList();
    }
}
