namespace Smart_Building.Models;

public class Building
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public ICollection<Floor> Floors { get; set; } = new List<Floor>();
    public ICollection<Report> Reports { get; set; } = new List<Report>();
    public ICollection<Prediction> Predictions { get; set; } = new List<Prediction>();
    public ICollection<BuildingScore> BuildingScores { get; set; } = new List<BuildingScore>();
}