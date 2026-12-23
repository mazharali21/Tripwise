using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using TripWise.Domain;
using TripWise.Infrastructure.Data;

namespace TripWise.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTripWiseInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        // The factory also registers a scoped TripWiseDbContext (used by Identity). Services create their
        // own short-lived contexts because Blazor components in one scope can run queries concurrently.
        services.AddDbContextFactory<TripWiseDbContext>(options =>
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 46))));
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedAccount = false;
                options.Password.RequiredLength = 8;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<TripWiseDbContext>();

        services.AddScoped<Services.CatalogQueries>();
        services.AddScoped<Services.AdminCatalogService>();
        services.AddScoped<Services.TripService>();
        services.AddScoped<Services.TripPlanner>();

        return services;
    }
}
