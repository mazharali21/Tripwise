using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TripWise.Domain;
using TripWise.Infrastructure.Data;

namespace TripWise.Infrastructure.Seed;

/// <summary>
/// Fills an empty catalog with Pakistan travel data. Once any destination exists this does nothing,
/// so edits and deletions made in the Admin Panel are never overwritten.
/// Prices are planning estimates in PKR and destination ratings are editorial starting values.
/// </summary>
public static class CatalogSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<TripWiseDbContext>>();
        await using var db = await factory.CreateDbContextAsync();
        if (await db.Destinations.AnyAsync())
            return;

        var categories = await db.Categories.ToDictionaryAsync(c => c.Name, StringComparer.OrdinalIgnoreCase);
        foreach (var (name, description) in PakistanCatalog.Categories)
        {
            if (!categories.ContainsKey(name))
                categories[name] = db.Categories.Add(new Category { Name = name, Description = description }).Entity;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(5));
        var destinations = new Dictionary<string, Destination>();
        foreach (var d in PakistanCatalog.Destinations)
        {
            destinations[d.Name] = db.Destinations.Add(new Destination
            {
                Name = d.Name, CountryCode = "PK", Region = d.Region, Category = categories[d.Category], Rating = d.Rating,
                BestSeason = d.Season, IdealDuration = d.Duration, Altitude = d.Altitude, EstimatedCost = d.Cost,
                Description = d.Description, ImageUrl = Image(d.Image)
            }).Entity;
        }

        void Add(TravelCatalogItem item, string destination, string category, string name, string description,
            string? image, string? address, decimal? price, PriceUnit unit)
        {
            item.Destination = destinations[destination];
            item.Category = categories[category];
            item.Name = name;
            item.Description = description;
            item.ImageUrl = Image(image);
            item.Address = address;
            if (price is not null)
                item.PriceEstimates.Add(new PriceEstimate { Amount = price.Value, CurrencyCode = "PKR", Unit = unit, EffectiveFrom = today });
            db.Add(item);
        }

        foreach (var a in PakistanCatalog.Attractions)
            Add(new Attraction { BestTimeToVisit = a.Season, OpeningHours = a.Hours, AdmissionRequired = a.Fee > 0 },
                a.Destination, a.Category, a.Name, a.Description, a.Image, null, a.Fee, PriceUnit.PerPerson);

        foreach (var h in PakistanCatalog.Hotels)
            Add(new Hotel { StarRating = h.Stars, RoomCount = 1, Amenities = h.Amenities },
                h.Destination, "Accommodation", h.Name, h.Description, h.Image, h.Address, h.Price, PriceUnit.PerNight);

        foreach (var r in PakistanCatalog.Restaurants)
            Add(new Restaurant { CuisineType = r.Cuisine, PriceLevel = r.Level, SupportsReservations = r.Level >= 3 },
                r.Destination, "Dining", r.Name, r.Description, r.Image, r.Address, r.Price, PriceUnit.PerPerson);

        foreach (var a in PakistanCatalog.Activities)
            Add(new Activity { ActivityType = a.Type, DurationMinutes = a.Minutes, DifficultyLevel = a.Difficulty },
                a.Destination, "Activities", a.Name, a.Description, a.Image, null, a.Price, PriceUnit.PerPerson);

        foreach (var t in PakistanCatalog.Transport)
            Add(new Transportation { Mode = t.Mode, IsPublicTransport = t.Mode is TransportationMode.Bus or TransportationMode.Train },
                t.Destination, "Transport", t.Name, t.Description, t.Image, null, t.Price, PriceUnit.PerTrip);

        await db.SaveChangesAsync();
        scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("CatalogSeeder")
            .LogInformation("Seeded {Count} Pakistan destinations.", destinations.Count);
    }

    private static string? Image(string? slug) => slug is null ? null : $"/images/places/{slug}.jpg";
}
