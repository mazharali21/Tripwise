using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TripWise.Domain;
using TripWise.Infrastructure.Data;

namespace TripWise.Infrastructure;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");
        var configuration = provider.GetRequiredService<IConfiguration>();

        var db = provider.GetRequiredService<TripWiseDbContext>();
        await db.Database.MigrateAsync();

        var email = configuration["AdminAccount:Email"]?.Trim();
        var password = configuration["AdminAccount:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation("Admin account seed skipped because AdminAccount is not configured.");
            return;
        }

        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var hasher = provider.GetRequiredService<IPasswordHasher<ApplicationUser>>();
        var admin = await userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = configuration["AdminAccount:FirstName"]?.Trim() is { Length: > 0 } firstName ? firstName : "Admin",
                LastName = configuration["AdminAccount:LastName"]?.Trim() is { Length: > 0 } lastName ? lastName : "User",
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow
            };
            admin.PasswordHash = hasher.HashPassword(admin, password);

            var createResult = await userManager.CreateAsync(admin);
            if (!createResult.Succeeded)
                throw new InvalidOperationException(FormatErrors("Could not create the admin account", createResult));

            logger.LogInformation("Created admin account {Email}.", email);
        }
        else if (!admin.IsActive || !await userManager.CheckPasswordAsync(admin, password))
        {
            admin.IsActive = true;
            admin.PasswordHash = hasher.HashPassword(admin, password);
            var updateResult = await userManager.UpdateSecurityStampAsync(admin);
            if (!updateResult.Succeeded)
                throw new InvalidOperationException(FormatErrors("Could not update the admin account", updateResult));

            logger.LogInformation("Updated admin account {Email}.", email);
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
            if (!roleResult.Succeeded)
                throw new InvalidOperationException(FormatErrors("Could not assign the Admin role", roleResult));
        }
    }

    private static string FormatErrors(string message, IdentityResult result) =>
        message + ": " + string.Join(", ", result.Errors.Select(error => error.Description));
}
