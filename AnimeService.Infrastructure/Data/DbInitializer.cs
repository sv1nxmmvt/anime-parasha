using AnimeService.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AnimeService.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<AnimeDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.MigrateAsync();

        // Seed roles
        if (!await roleManager.RoleExistsAsync("Administrator"))
            await roleManager.CreateAsync(new IdentityRole("Administrator"));
        if (!await roleManager.RoleExistsAsync("User"))
            await roleManager.CreateAsync(new IdentityRole("User"));

        // Seed genres
        var genreNames = new[]
        {
            "Сёнэн",
            "Сёдзё",
            "Экшн",
            "Романтика",
            "Фэнтези",
            "Спорт",
            "Ужасы"
        };

        foreach (var name in genreNames)
        {
            if (!await context.Genres.AnyAsync(g => g.Name == name))
            {
                context.Genres.Add(new Genre { Name = name });
            }
        }

        await context.SaveChangesAsync();

        // Seed admin user
        const string adminEmail = "admin@animeservice.local";
        const string adminPassword = "Admin123";

        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                DisplayName = "Administrator",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Administrator");
            }
        }
    }
}
