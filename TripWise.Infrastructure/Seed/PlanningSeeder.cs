using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TripWise.Domain;
using TripWise.Infrastructure.Data;

namespace TripWise.Infrastructure.Seed;

/// <summary>
/// Adds planner data (maps, services, networks, base costs) to the seeded destinations. It runs once: as soon as any
/// destination has a map it does nothing, so changes made in the Admin Panel are never overwritten.
/// </summary>
public static class PlanningSeeder
{
    private const string MapSource = "OpenStreetMap contributors";

    private sealed record Area(string Key, double Lat, double Lon, List<MapPlace> Services);

    private sealed record MapPlace(
        LocalServiceType Type, string Name, string? Phone, string? Address, string? Detail, double Km, double Lat, double Lon);

    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<TripWiseDbContext>>();
        await using var db = await factory.CreateDbContextAsync();
        if (await db.Destinations.AnyAsync(d => d.MapKey != null))
            return;

        var destinations = await db.Destinations.Where(d => d.CountryCode == "PK").ToDictionaryAsync(d => d.Name, StringComparer.OrdinalIgnoreCase);
        var categories = await db.Categories.ToDictionaryAsync(c => c.Name, StringComparer.OrdinalIgnoreCase);
        var items = await db.TravelCatalogItems.Include(i => i.Destination).ToListAsync();
        var estimates = await db.PriceEstimates.Where(p => p.CategoryId != null).ToListAsync();
        var rules = await db.RecommendationRules.ToListAsync();
        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(5));

        foreach (var (name, area) in await ReadAreasAsync())
        {
            if (!destinations.TryGetValue(name, out var destination))
                continue;
            destination.MapKey = area.Key;
            destination.Latitude = area.Lat;
            destination.Longitude = area.Lon;
            foreach (var place in area.Services)
            {
                db.LocalServices.Add(new LocalService
                {
                    Destination = destination, Type = place.Type, Name = place.Name, Phone = place.Phone, Address = place.Address,
                    Latitude = place.Lat, Longitude = place.Lon, Source = MapSource,
                    Description = place.Km >= 15 ? $"{place.Detail ?? "Mapped place"}, about {place.Km:0} km away in a straight line" : place.Detail
                });
            }
        }

        foreach (var (name, lat, lon) in PlanningCatalog.Positions)
        {
            foreach (var item in items.Where(i => i.Name == name && i.Latitude is null))
                (item.Latitude, item.Longitude) = (lat, lon);
        }

        void AddItem(TravelCatalogItem item, string destination, string category, string name, string? description, decimal? price, PriceUnit unit)
        {
            if (!destinations.TryGetValue(destination, out var target) || !categories.TryGetValue(category, out var group)
                || items.Any(i => i.DestinationId == target.Id && i.Name == name))
                return;
            (item.Destination, item.Category, item.Name, item.Description) = (target, group, name, description);
            if (price is not null)
                item.PriceEstimates.Add(new PriceEstimate { Amount = price.Value, CurrencyCode = "PKR", Unit = unit, EffectiveFrom = today });
            db.Add(item);
        }

        void AddEstimate(string destination, string category, decimal amount, PriceUnit unit)
        {
            if (!destinations.TryGetValue(destination, out var target) || !categories.TryGetValue(category, out var group)
                || estimates.Any(p => p.CategoryId == group.Id && p.DestinationId == target.Id && p.Unit == unit))
                return;
            db.PriceEstimates.Add(new PriceEstimate { Category = group, Destination = target, Amount = amount, CurrencyCode = "PKR", Unit = unit, EffectiveFrom = today });
        }

        foreach (var cost in PlanningCatalog.Costs)
        {
            AddEstimate(cost.Destination, "Accommodation", cost.Room, PriceUnit.PerNight);
            AddEstimate(cost.Destination, "Dining", cost.Meal, PriceUnit.PerPerson);
            AddItem(new Transportation { Mode = TransportationMode.Bus, IsPublicTransport = true, IsLocal = true }, cost.Destination, "Transport",
                $"Shared local transport, {cost.Destination}", "Vans, buses and shared rides between the main spots. Price is per person for a day.", cost.Local, PriceUnit.PerDay);
            AddItem(new Transportation { Mode = TransportationMode.RentalCar, IsLocal = true, Capacity = 4 }, cost.Destination, "Transport",
                $"Car with driver, {cost.Destination}", "A private car for up to four people, including the drive there. Price is per car for a day.", cost.Car, PriceUnit.PerDay);
            if (cost.Route is not null)
                AddItem(new Transportation { Mode = cost.Mode, IsPublicTransport = true }, cost.Destination, "Transport",
                    cost.Route, "Public transport. Price is one way per person.", cost.Fare, PriceUnit.PerTrip);
        }

        foreach (var a in PlanningCatalog.Attractions)
            AddItem(new Attraction { BestTimeToVisit = a.Season, AdmissionRequired = a.Fee > 0, Latitude = a.Lat, Longitude = a.Lon },
                a.Destination, a.Category, a.Name, a.Description, a.Fee, PriceUnit.PerPerson);

        foreach (var survey in PlanningCatalog.Networks)
        {
            if (!destinations.TryGetValue(survey.Destination, out var destination))
                continue;
            for (var i = 0; i < survey.Networks.Length; i++)
                db.LocalServices.Add(new LocalService
                {
                    Destination = destination, Type = LocalServiceType.MobileNetwork, Name = survey.Networks[i].Name, Rank = i + 1,
                    SignalPercent = survey.Networks[i].Signal, Description = $"Surveyed in {survey.Place}.", Source = survey.Source
                });
        }

        foreach (var food in PlanningCatalog.Foods)
            if (destinations.TryGetValue(food.Destination, out var destination))
                db.LocalServices.Add(new LocalService { Destination = destination, Type = LocalServiceType.LocalFood, Name = food.Name, Description = food.Description });

        foreach (var help in PlanningCatalog.Help)
            if (destinations.TryGetValue(help.Destination, out var destination))
                db.LocalServices.Add(new LocalService
                {
                    Destination = destination, Type = LocalServiceType.Mechanic, Name = help.Name, Description = help.Description,
                    Phone = help.Phone, Rank = 1, Source = "City Traffic Police Murree, January 2026"
                });

        foreach (var rule in PlanningCatalog.Rules)
            if (categories.TryGetValue(rule.Category, out var category) && !rules.Any(r => r.CategoryId == category.Id))
                db.RecommendationRules.Add(new RecommendationRule
                {
                    Category = category, Name = rule.Name, Description = rule.Description,
                    MinimumBudgetPercent = rule.Min, MaximumBudgetPercent = rule.Max
                });

        await db.SaveChangesAsync();
        scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("PlanningSeeder")
            .LogInformation("Added trip planner data to {Count} destinations.", destinations.Count);
    }

    private static async Task<Dictionary<string, Area>> ReadAreasAsync()
    {
        await using var stream = typeof(PlanningSeeder).Assembly.GetManifestResourceStream("TripWise.Infrastructure.Seed.local-services.json")
            ?? throw new InvalidOperationException("The local services seed file is missing.");
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() } };
        return await JsonSerializer.DeserializeAsync<Dictionary<string, Area>>(stream, options) ?? [];
    }
}
