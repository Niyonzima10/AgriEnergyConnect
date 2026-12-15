using AgriEnergyConnect.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgriEnergyConnect.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        await db.Database.MigrateAsync();

        // 1. Roles
        foreach (var role in new[] { "Farmer", "Employee" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 2. Users
        await EnsureUserAsync(userManager, "employee@agri.com", "Employee@123", "Employee");
        var farmer1Id = await EnsureUserAsync(userManager, "thandi@agri.com", "Farmer@123", "Farmer");
        var farmer2Id = await EnsureUserAsync(userManager, "pieter@agri.com", "Farmer@123", "Farmer");

        // 3. Farmers and products (only if the table is empty)
        if (!await db.Farmers.AnyAsync())
        {
            var thandi = new Farmer
            {
                FullName = "Thandi Nkosi",
                FarmName = "Green Valley Farm",
                Location = "Stellenbosch",
                Email = "thandi@agri.com",
                Phone = "0821234567",
                UserId = farmer1Id,
                Products =
                {
                    new Product { Name = "Organic Tomatoes", Category = "Vegetables", ProductionDate = new DateTime(2026, 9, 12) },
                    new Product { Name = "Spinach", Category = "Vegetables", ProductionDate = new DateTime(2026, 10, 3) },
                    new Product { Name = "Biogas Slurry Fertiliser", Category = "Fertiliser", ProductionDate = new DateTime(2026, 11, 1) }
                }
            };

            var pieter = new Farmer
            {
                FullName = "Pieter van Wyk",
                FarmName = "Sunrise Orchards",
                Location = "Paarl",
                Email = "pieter@agri.com",
                Phone = "0837654321",
                UserId = farmer2Id,
                Products =
                {
                    new Product { Name = "Apples", Category = "Fruit", ProductionDate = new DateTime(2026, 8, 20) },
                    new Product { Name = "Pears", Category = "Fruit", ProductionDate = new DateTime(2026, 9, 25) },
                    new Product { Name = "Solar-Dried Apricots", Category = "Dried Goods", ProductionDate = new DateTime(2026, 11, 15) }
                }
            };

            db.Farmers.AddRange(thandi, pieter);
            await db.SaveChangesAsync();
        }
    }

    private static async Task<string> EnsureUserAsync(
        UserManager<IdentityUser> userManager, string email, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true   // skips the email confirmation step
            };
            await userManager.CreateAsync(user, password);
            await userManager.AddToRoleAsync(user, role);
        }
        return user.Id;
    }
}
