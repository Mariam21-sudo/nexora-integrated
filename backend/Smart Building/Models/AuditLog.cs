namespace Smart_Building.Models;

public class AuditLog
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int DeviceId { get; set; }
    public string Action { get; set; } = string.Empty;
    public DateTime Ts { get; set; }

    public User User { get; set; } = null!;
    public Device Device { get; set; } = null!;
}