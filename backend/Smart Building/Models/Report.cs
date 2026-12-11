namespace Smart_Building.Models;

public class Report
{
    public int Id { get; set; }
    public int BuildingId { get; set; }
    public DateTime Period { get; set; }
    public decimal TotalKwh { get; set; }
    public decimal SavedKwh { get; set; }

    public Building Building { get; set; } = null!;
}