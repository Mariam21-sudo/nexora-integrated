namespace Smart_Building.Models;

public class Prediction
{
    public int Id { get; set; }
    public int BuildingId { get; set; }
    public DateTime Period { get; set; }
    public decimal PredictedKwh { get; set; }
    public decimal? ActualKwh { get; set; }
    public string Method { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Building Building { get; set; } = null!;
}