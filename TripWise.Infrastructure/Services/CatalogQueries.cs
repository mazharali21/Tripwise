using Microsoft.EntityFrameworkCore;
using TripWise.Domain;
using TripWise.Infrastructure.Data;

namespace TripWise.Infrastructure.Services;

public sealed record DestinationCard(
    int Id, string Name, string Region, string Category, decimal? Rating, string? BestSeason,
    string? IdealDuration, string? Altitude, decimal EstimatedCost, string Description, string? ImageUrl);

public sealed record PlaceFact(string Icon, string Label, string Value);

/// <summary>A hotel, restaurant, attraction, activity or transport option as shown on public pages.</summary>
public sealed record PlaceItem(
    int Id, int DestinationId, string Name, string Location, string Region, string Label, string Description,
    string? ImageUrl, decimal? Rating, decimal? Price, string PriceUnit, IReadOnlyList<PlaceFact> Facts);

public sealed record DestinationDetail(
    DestinationCard Info,
    IReadOnlyList<PlaceItem> Attractions,
    IReadOnlyList<PlaceItem> Hotels,
    IReadOnlyList<PlaceItem> Restaurants,
    IReadOnlyList<PlaceItem> Activities,
    IReadOnlyList<PlaceItem> Transportation);

/// <summary>Read-only catalog queries for the public site. Only active records are returned.</summary>
public sealed class CatalogQueries(IDbContextFactory<TripWiseDbContext> contextFactory)
{
    public async Task<List<DestinationCard>> GetDestinationsAsync()
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await ProjectDestinations(db.Destinations.Where(d => d.IsActive)
                .OrderByDescending(d => d.Rating).ThenBy(d => d.Name))
            .ToListAsync();
    }

    public async Task<DestinationDetail?> GetDestinationAsync(int id)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var info = await ProjectDestinations(db.Destinations.Where(d => d.Id == id && d.IsActive))
            .FirstOrDefaultAsync();
        if (info is null)
            return null;

        return new DestinationDetail(
            info,
            await LoadAttractionsAsync(db, id),
            await LoadHotelsAsync(db, id),
            await LoadRestaurantsAsync(db, id),
            await LoadActivitiesAsync(db, id),
            await LoadTransportationAsync(db, id));
    }

    public async Task<IReadOnlyList<PlaceItem>> GetHotelsAsync()
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await LoadHotelsAsync(db, null);
    }

    public async Task<IReadOnlyList<PlaceItem>> GetRestaurantsAsync()
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await LoadRestaurantsAsync(db, null);
    }

    public async Task<IReadOnlyList<PlaceItem>> GetAttractionsAsync()
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await LoadAttractionsAsync(db, null);
    }

    private static IQueryable<DestinationCard> ProjectDestinations(IQueryable<Destination> query) =>
        query.AsNoTracking().Select(d => new DestinationCard(
            d.Id, d.Name, d.Region ?? "", d.Category != null ? d.Category.Name : "", d.Rating, d.BestSeason,
            d.IdealDuration, d.Altitude, d.EstimatedCost, d.Description ?? "", d.ImageUrl));

    private static IQueryable<T> Visible<T>(IQueryable<T> query, int? destinationId) where T : TravelCatalogItem =>
        query.AsNoTracking()
            .Include(item => item.Destination)
            .Include(item => item.Category)
            .Include(item => item.PriceEstimates)
            .Where(item => item.IsActive && item.Destination.IsActive
                && (destinationId == null || item.DestinationId == destinationId))
            .OrderBy(item => item.Name);

    private static async Task<IReadOnlyList<PlaceItem>> LoadHotelsAsync(TripWiseDbContext db, int? destinationId) =>
        (await Visible(db.Hotels, destinationId).ToListAsync())
        .Select(hotel => ToPlace(hotel, "Hotel", hotel.StarRating > 0 ? hotel.StarRating : null, "/ night",
            ("bi-stars", "Facilities", hotel.Amenities),
            ("bi-door-open", "Rooms", hotel.RoomCount > 1 ? hotel.RoomCount.ToString() : null)))
        .ToList();

    private static async Task<IReadOnlyList<PlaceItem>> LoadRestaurantsAsync(TripWiseDbContext db, int? destinationId) =>
        (await Visible(db.Restaurants, destinationId).ToListAsync())
        .Select(restaurant => ToPlace(restaurant, restaurant.CuisineType, restaurant.Rating, "/ person",
            ("bi-wallet2", "Price range", PriceLevelName(restaurant.PriceLevel)),
            ("bi-calendar-check", "Reservations", restaurant.SupportsReservations ? "Accepted" : "Walk-in")))
        .ToList();

    private static async Task<IReadOnlyList<PlaceItem>> LoadAttractionsAsync(TripWiseDbContext db, int? destinationId) =>
        (await Visible(db.Attractions, destinationId).ToListAsync())
        .Select(attraction => ToPlace(attraction, attraction.Category.Name, null, "entry",
            ("bi-calendar3", "Best time to visit", attraction.BestTimeToVisit),
            ("bi-clock", "Opening hours", attraction.OpeningHours)))
        .ToList();

    private static async Task<IReadOnlyList<PlaceItem>> LoadActivitiesAsync(TripWiseDbContext db, int? destinationId) =>
        (await Visible(db.Activities, destinationId).ToListAsync())
        .Select(activity => ToPlace(activity, activity.ActivityType, null, "/ person",
            ("bi-clock", "Duration", FormatDuration(activity.DurationMinutes)),
            ("bi-speedometer2", "Difficulty", activity.DifficultyLevel)))
        .ToList();

    private static async Task<IReadOnlyList<PlaceItem>> LoadTransportationAsync(TripWiseDbContext db, int? destinationId) =>
        (await Visible(db.Transportation, destinationId).ToListAsync())
        .Select(transport => ToPlace(transport, transport.Mode.ToString(), null,
            CurrentEstimate(transport.PriceEstimates)?.Unit == PriceUnit.PerDay ? "/ day" : "/ trip"))
        .ToList();

    private static PlaceItem ToPlace(
        TravelCatalogItem item, string label, decimal? rating, string priceUnit,
        params (string Icon, string Label, string? Value)[] facts)
    {
        var allFacts = facts.Append(("bi-geo-alt", "Address", item.Address));
        return new PlaceItem(
            item.Id, item.DestinationId, item.Name, item.Destination.Name, item.Destination.Region ?? "", label,
            item.Description ?? "", item.ImageUrl, rating, CurrentPrice(item.PriceEstimates), priceUnit,
            allFacts.Where(fact => !string.IsNullOrWhiteSpace(fact.Item3))
                .Select(fact => new PlaceFact(fact.Item1, fact.Item2, fact.Item3!)).ToList());
    }

    internal static decimal? CurrentPrice(IEnumerable<PriceEstimate> prices) =>
        CurrentEstimate(prices)?.Amount;

    internal static PriceEstimate? CurrentEstimate(IEnumerable<PriceEstimate> prices)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(5)); // Pakistan standard time
        return prices
            .Where(price => price.CurrencyCode == "PKR" && price.EffectiveFrom <= today
                && (price.EffectiveTo == null || price.EffectiveTo >= today))
            .MaxBy(price => price.EffectiveFrom);
    }

    public static string PriceLevelName(int level) => level switch
    {
        1 => "Budget",
        2 => "Mid-range",
        3 => "Upscale",
        _ => "Fine dining"
    };

    public static string? FormatDuration(int? minutes) => minutes switch
    {
        null => null,
        < 60 => $"{minutes} min",
        _ when minutes % 60 == 0 => $"{minutes / 60} hr",
        _ => $"{minutes / 60} hr {minutes % 60} min"
    };
}
