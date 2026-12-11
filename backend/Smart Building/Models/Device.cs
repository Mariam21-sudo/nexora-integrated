namespace Smart_Building.Models;

public class Device
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int TypeId { get; set; }
    public string Vendor { get; set; } = string.Empty;
    public string Serial { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public Room Room { get; set; } = null!;
    public DeviceType DeviceType { get; set; } = null!;

    public ICollection<DeviceReading> DeviceReadings { get; set; } = new List<DeviceReading>();
    public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}