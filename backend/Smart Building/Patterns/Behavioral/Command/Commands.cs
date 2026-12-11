
using Smart_Building.Models;
using Smart_Building.Data;
using Smart_Building.Patterns.Behavioral.State;
using Microsoft.EntityFrameworkCore;

namespace Smart_Building.Patterns.Behavioral.Command;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class TurnOnCommand : ICommand
{
    private readonly Device _device;
    private readonly AppDbContext _context;
    private string _previousStatus = string.Empty;

    public TurnOnCommand(Device device, AppDbContext context)
    {
        _device = device;
        _context = context;
    }

    // Constructor used when restoring a previous status
    public TurnOnCommand(
        Device device,
        AppDbContext context,
        string previousStatus)
    {
        _device = device;
        _context = context;
        _previousStatus = previousStatus;
    }

    public void Execute()
    {
        _previousStatus = _device.Status;

        IDeviceState current = StateLookup.FromStatus(_device.Status);
        _device.Status = current.On().Name;

        SaveChanges();
    }

    public void Undo()
    {
        _device.Status = _previousStatus;
        SaveChanges();
    }

    private void SaveChanges()
    {
        var entry = _context.Entry(_device);

        if (entry.State == EntityState.Detached)
        {
            _context.Devices.Attach(_device);
            _context.Entry(_device)
                .Property(d => d.Status).IsModified = true;
        }

        _context.SaveChanges();
    }
}

public class TurnOffCommand : ICommand
{
    private readonly Device _device;
    private readonly AppDbContext _context;
    private string _previousStatus = string.Empty;

    public TurnOffCommand(Device device, AppDbContext context)
    {
        _device = device;
        _context = context;
    }

    // Constructor used when restoring a previous status
    public TurnOffCommand(
        Device device,
        AppDbContext context,
        string previousStatus)
    {
        _device = device;
        _context = context;
        _previousStatus = previousStatus;
    }

    public void Execute()
    {
        _previousStatus = _device.Status;

        IDeviceState current = StateLookup.FromStatus(_device.Status);
        _device.Status = current.Off().Name;

        SaveChanges();
    }

    public void Undo()
    {
        _device.Status = _previousStatus;
        SaveChanges();
    }

    private void SaveChanges()
    {
        var entry = _context.Entry(_device);

        if (entry.State == EntityState.Detached)
        {
            _context.Devices.Attach(_device);
            _context.Entry(_device)
                .Property(d => d.Status).IsModified = true;
        }

        _context.SaveChanges();
    }
}

internal static class StateLookup
{
    public static IDeviceState FromStatus(string status)
    {
        return status switch
        {
            "On" => new OnState(),
            "Fault" => new FaultState(),
            _ => new OffState()
        };
    }
}
