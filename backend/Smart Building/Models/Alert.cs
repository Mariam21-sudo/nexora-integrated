namespace Smart_Building.Models;

public class Alert
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public string Severity { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Device Device { get; set; } = null!;
}