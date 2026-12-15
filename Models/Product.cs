using System.ComponentModel.DataAnnotations;

namespace AgriEnergyConnect.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(50)]
    public string Category { get; set; } = "";

    [Required, DataType(DataType.Date)]
    public DateTime ProductionDate { get; set; } = DateTime.Today;

    public int FarmerId { get; set; }
    public Farmer? Farmer { get; set; }
}
