namespace Smart_Building.Models;

public class BuildingScore
{
    public int Id { get; set; }
    public int BuildingId { get; set; }
    public DateTime Period { get; set; }
    public decimal Score { get; set; }
    public decimal ConsumptionPts { get; set; }
    public decimal UptimePts { get; set; }
    public decimal AlertsPts { get; set; }

    public Building Building { get; set; } = null!;
}