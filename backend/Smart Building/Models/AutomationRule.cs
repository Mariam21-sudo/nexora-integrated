namespace Smart_Building.Models;

public class AutomationRule
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string Condition { get; set; } = string.Empty;
    public decimal Threshold { get; set; }
    public string Action { get; set; } = string.Empty;
    public bool Enabled { get; set; }

    public Room Room { get; set; } = null!;
}