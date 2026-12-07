using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SupportHub.Data.Entities;
using SupportHub.Shared.Constants;

namespace SupportHub.Data.Seed;

public static class DbSeeder
{
    private static readonly string[] DefaultCategories =
        { "Technical Issue", "Account", "Network", "Software", "Hardware", "Other" };

    public static async Task SeedAsync(IServiceProvider services, SuperAdminSeedOptions options)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        await SeedRolesAsync(services.GetRequiredService<RoleManager<IdentityRole>>());
        await SeedCategoriesAsync(db);
        await SeedSuperAdminAsync(services.GetRequiredService<UserManager<ApplicationUser>>(), options);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private static async Task SeedCategoriesAsync(ApplicationDbContext db)
    {
        var existing = await db.Categories.Select(c => c.Name).ToListAsync();
        var missing = DefaultCategories.Where(n => !existing.Contains(n)).ToList();
        if (missing.Count == 0) return;

        db.Categories.AddRange(missing.Select(n => new Category { Name = n }));
        await db.SaveChangesAsync();
    }

    private static async Task SeedSuperAdminAsync(UserManager<ApplicationUser> userManager, SuperAdminSeedOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Email) || string.IsNullOrWhiteSpace(options.Password))
        {
            throw new InvalidOperationException(
                "SuperAdmin credentials are missing. Run from the SupportHub.Web folder:\n" +
                "  dotnet user-secrets set \"SuperAdmin:Email\" \"superadmin@supporthub.local\"\n" +
                "  dotnet user-secrets set \"SuperAdmin:Password\" \"<a strong password>\"\n" +
                "  dotnet user-secrets set \"SuperAdmin:FullName\" \"Super Admin\"");
        }

        var existing = await userManager.FindByEmailAsync(options.Email);
        if (existing is not null)
        {
            if (!await userManager.IsInRoleAsync(existing, Roles.SuperAdmin))
                await userManager.AddToRoleAsync(existing, Roles.SuperAdmin);
            return;
        }

        var superAdmin = new ApplicationUser
        {
            UserName = options.Email,
            Email = options.Email,
            EmailConfirmed = true,
            FullName = string.IsNullOrWhiteSpace(options.FullName) ? "Super Admin" : options.FullName
        };

        var create = await userManager.CreateAsync(superAdmin, options.Password);
        if (!create.Succeeded)
        {
            var errors = string.Join("; ", create.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Could not create the SuperAdmin: {errors}");
        }

        await userManager.AddToRoleAsync(superAdmin, Roles.SuperAdmin);
    }
}
