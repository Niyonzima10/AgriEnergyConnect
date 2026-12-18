using AgriEnergyConnect.Data;
using AgriEnergyConnect.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgriEnergyConnect.Pages.Farmers;

[Authorize(Roles = "Employee")]
public class ProductsModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public ProductsModel(ApplicationDbContext db)
    {
        _db = db;
    }

    [BindProperty(SupportsGet = true)]
    public int? FarmerId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? From { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? To { get; set; }

    public List<Product> Products { get; set; } = new();
    public SelectList FarmerList { get; set; } = new SelectList(Array.Empty<string>());
    public SelectList CategoryList { get; set; } = new SelectList(Array.Empty<string>());

    public async Task OnGetAsync()
    {
        // Fill the dropdowns
        var farmers = await _db.Farmers.OrderBy(f => f.FullName).ToListAsync();
        FarmerList = new SelectList(farmers, "Id", "FullName");

        var categories = await _db.Products
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
        CategoryList = new SelectList(categories);

        // Validate the date range
        if (From.HasValue && To.HasValue && From.Value.Date > To.Value.Date)
        {
            ModelState.AddModelError(string.Empty, "The 'From' date must not be after the 'To' date.");
            return;
        }

        // Build the query one filter at a time
        var query = _db.Products.Include(p => p.Farmer).AsQueryable();

        if (FarmerId.HasValue)
            query = query.Where(p => p.FarmerId == FarmerId.Value);

        if (!string.IsNullOrEmpty(Category))
            query = query.Where(p => p.Category == Category);

        if (From.HasValue)
            query = query.Where(p => p.ProductionDate >= From.Value.Date);

        if (To.HasValue)
            query = query.Where(p => p.ProductionDate <= To.Value.Date);

        Products = await query
            .OrderBy(p => p.Farmer!.FullName)
            .ThenByDescending(p => p.ProductionDate)
            .ToListAsync();
    }
}
