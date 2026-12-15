using Microsoft.AspNetCore.Mvc;
using AgriEnergyConnect.Data;
using AgriEnergyConnect.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgriEnergyConnect.Pages.Products;

[Authorize(Roles = "Farmer")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public IndexModel(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public Farmer? CurrentFarmer { get; set; }
    public List<Product> Products { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);

        // Only the logged-in farmer's own products are loaded
        CurrentFarmer = await _db.Farmers
            .Include(f => f.Products)
            .FirstOrDefaultAsync(f => f.UserId == userId);

        Products = CurrentFarmer?.Products
            .OrderByDescending(p => p.ProductionDate)
            .ToList() ?? new List<Product>();
    }
}
