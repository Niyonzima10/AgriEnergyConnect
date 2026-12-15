using System.ComponentModel.DataAnnotations;

namespace AgriEnergyConnect.Models;

public class Farmer
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, StringLength(100)]
    public string FarmName { get; set; } = "";

    [Required, StringLength(100)]
    public string Location { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Phone]
    public string? Phone { get; set; }

    // Links this farmer to their login account
    public string? UserId { get; set; }

    public List<Product> Products { get; set; } = new();
}
