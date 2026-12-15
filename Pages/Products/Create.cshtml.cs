using AgriEnergyConnect.Data;
using AgriEnergyConnect.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgriEnergyConnect.Pages.Products;

[Authorize(Roles = "Farmer")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public CreateModel(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    public SelectList CategoryList { get; } = new SelectList(new[]
    {
        "Vegetables", "Fruit", "Grain", "Dairy", "Livestock",
        "Fertiliser", "Dried Goods", "Other"
    });

    public void OnGet()
    {
        Product.ProductionDate = DateTime.Today;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = _userManager.GetUserId(User);
        var farmer = await _db.Farmers.FirstOrDefaultAsync(f => f.UserId == userId);

        if (farmer == null)
        {
            ModelState.AddModelError(string.Empty, "No farmer profile is linked to your account.");
            return Page();
        }

        if (Product.ProductionDate.Date > DateTime.Today)
        {
            ModelState.AddModelError("Product.ProductionDate", "Production date cannot be in the future.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            // The farmer comes from the login, never from the form
            Product.FarmerId = farmer.Id;
            Product.Id = 0;
            _db.Products.Add(Product);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "The product could not be saved. Please try again.");
            return Page();
        }

        TempData["Message"] = $"\"{Product.Name}\" was added.";
        return RedirectToPage("Index");
    }
}
