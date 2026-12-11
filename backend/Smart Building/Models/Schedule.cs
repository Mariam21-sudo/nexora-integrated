namespace Smart_Building.Models;

public class Schedule
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string Days { get; set; } = string.Empty;

    public Device Device { get; set; } = null!;
}