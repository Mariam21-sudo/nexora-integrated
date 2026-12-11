namespace Smart_Building.Models;

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

public class Floor
{
    public int Id { get; set; }
    public int BuildingId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }

    [ValidateNever]
    public Building Building { get; set; } = null!;
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}