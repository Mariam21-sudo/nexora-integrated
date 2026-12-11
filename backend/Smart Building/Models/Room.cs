namespace Smart_Building.Models;

public class Room
{
    public int Id { get; set; }
    public int FloorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Capacity { get; set; }

    public Floor Floor { get; set; } = null!;
    public ICollection<Device> Devices { get; set; } = new List<Device>();
    public ICollection<AutomationRule> AutomationRules { get; set; } = new List<AutomationRule>();
}