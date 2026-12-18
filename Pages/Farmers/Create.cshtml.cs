using System.ComponentModel.DataAnnotations;
using AgriEnergyConnect.Data;
using AgriEnergyConnect.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgriEnergyConnect.Pages.Farmers;

[Authorize(Roles = "Employee")]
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
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required, StringLength(100)]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = "";

        [Required, StringLength(100)]
        [Display(Name = "Farm name")]
        public string FarmName { get; set; } = "";

        [Required, StringLength(100)]
        public string Location { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Phone]
        public string? Phone { get; set; }

        [Required, StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Temporary password")]
        public string Password { get; set; } = "";
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (await _userManager.FindByEmailAsync(Input.Email) != null)
        {
            ModelState.AddModelError("Input.Email", "An account with this email already exists.");
            return Page();
        }

        // 1. Create the login account
        var user = new IdentityUser
        {
            UserName = Input.Email,
            Email = Input.Email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();
        }

        await _userManager.AddToRoleAsync(user, "Farmer");

        // 2. Create the farmer profile linked to that account
        try
        {
            _db.Farmers.Add(new Farmer
            {
                FullName = Input.FullName,
                FarmName = Input.FarmName,
                Location = Input.Location,
                Email = Input.Email,
                Phone = Input.Phone,
                UserId = user.Id
            });
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Undo the login account so we never leave half-finished data behind
            await _userManager.DeleteAsync(user);
            ModelState.AddModelError(string.Empty, "The farmer could not be saved. Please try again.");
            return Page();
        }

        TempData["Message"] = $"Farmer \"{Input.FullName}\" was added.";
        return RedirectToPage("Index");
    }
}
