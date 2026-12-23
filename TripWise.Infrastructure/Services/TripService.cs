using Microsoft.EntityFrameworkCore;
using TripWise.Domain;
using TripWise.Infrastructure.Data;

namespace TripWise.Infrastructure.Services;

public sealed record SavedPlaceItem(int Id, string Name, string Kind, string Location, string Link, string? ImageUrl);

public sealed record UserStats(int Planned, int Saved, int Upcoming, int Completed);

/// <summary>Trips and saved places belonging to a signed-in user. Every query is scoped to the user.</summary>
public sealed class TripService(IDbContextFactory<TripWiseDbContext> contextFactory)
{
    public async Task AddTripAsync(
        Guid userId, int destinationId, DateOnly startDate, int days, int travelers, decimal budget)
    {
        Validate(startDate, days, travelers, budget);
        await using var db = await contextFactory.CreateDbContextAsync();
        var destination = await db.Destinations.SingleOrDefaultAsync(d => d.Id == destinationId && d.IsActive)
            ?? throw new InvalidOperationException("This destination is no longer available.");

        db.Trips.Add(new Trip
        {
            UserId = userId,
            DestinationId = destinationId,
            Name = destination.Name,
            StartDate = startDate,
            DurationDays = days,
            TravelerCount = travelers,
            Budget = budget,
            Status = TripStatus.Planned
        });
        await db.SaveChangesAsync();
    }

    /// <summary>Saves a proposal as a trip with its choices, recommended places and day plan, and returns the trip id.</summary>
    public async Task<int> SavePlanAsync(Guid userId, TripPlan plan)
    {
        var request = plan.Request;
        Validate(request.StartDate, request.Days, request.Travelers, request.Budget);
        var now = DateTimeOffset.UtcNow;
        var trip = new Trip
        {
            UserId = userId,
            DestinationId = request.DestinationId,
            Name = plan.Area.Destination.Name,
            StartDate = request.StartDate,
            DurationDays = request.Days,
            TravelerCount = request.Travelers,
            Budget = request.Budget,
            Status = TripStatus.Planned,
            Itinerary = new Itinerary
            {
                Name = $"{request.Days} day(s) in {plan.Area.Destination.Name}",
                Notes = $"Estimated total PKR {plan.Total:N0}. {plan.StayName}.",
                UpdatedAt = now
            }
        };
        trip.Preferences.Add(new TripPreference
        {
            Type = PreferenceType.Transportation, Value = request.PrivateCar ? "Private car" : "Public transport"
        });
        foreach (var interest in request.Interests.Distinct())
            trip.Preferences.Add(new TripPreference { Type = PreferenceType.Interest, Value = interest });

        var rank = 1;
        var picks = new[] { plan.Hotel }.OfType<PlanPick>().Concat(plan.Spots).Concat(plan.Restaurants).DistinctBy(p => p.Item.Id);
        foreach (var pick in picks)
            trip.Recommendations.Add(new TripRecommendation { CatalogItemId = pick.Item.Id, Score = pick.Score, Reason = pick.Reason, Rank = rank++, CreatedAt = now });

        foreach (var day in plan.Stops.GroupBy(s => s.Day))
        {
            var order = 1;
            foreach (var stop in day)
                trip.Itinerary.Items.Add(new ItineraryItem
                {
                    DayNumber = stop.Day, SortOrder = order++, Title = stop.Title.Length > 150 ? stop.Title[..150] : stop.Title,
                    StartTime = stop.Start, EndTime = stop.End, EstimatedCost = stop.Cost, Notes = stop.Note, CatalogItemId = stop.CatalogItemId
                });
        }

        await using var db = await contextFactory.CreateDbContextAsync();
        if (!await db.Destinations.AnyAsync(d => d.Id == request.DestinationId && d.IsActive))
            throw new InvalidOperationException("This destination is no longer available.");
        db.Trips.Add(trip);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException("Some places in this plan have changed. Create the plan again and save it.");
        }
        return trip.Id;
    }

    /// <summary>One trip with its day plan, or null when it does not belong to the user.</summary>
    public async Task<Trip?> GetTripAsync(Guid userId, int tripId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Trips.AsNoTracking()
            .Include(t => t.Destination).Include(t => t.Preferences)
            .Include(t => t.Itinerary!).ThenInclude(i => i.Items)
            .AsSplitQuery()
            .SingleOrDefaultAsync(t => t.Id == tripId && t.UserId == userId);
    }

    public async Task<List<Trip>> GetTripsAsync(Guid userId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Trips.AsNoTracking().Include(trip => trip.Destination).Include(trip => trip.Itinerary)
            .Where(trip => trip.UserId == userId)
            .OrderBy(trip => trip.StartDate)
            .ToListAsync();
    }

    public async Task UpdateTripAsync(
        Guid userId, int tripId, DateOnly startDate, int days, int travelers, decimal budget, TripStatus status)
    {
        Validate(startDate, days, travelers, budget, allowPast: true);
        await using var db = await contextFactory.CreateDbContextAsync();
        var trip = await db.Trips.SingleOrDefaultAsync(t => t.Id == tripId && t.UserId == userId)
            ?? throw new InvalidOperationException("This trip no longer exists.");
        trip.StartDate = startDate;
        trip.DurationDays = days;
        trip.TravelerCount = travelers;
        trip.Budget = budget;
        trip.Status = status;
        trip.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync();
    }

    public async Task DeleteTripAsync(Guid userId, int tripId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var trip = await db.Trips.SingleOrDefaultAsync(t => t.Id == tripId && t.UserId == userId);
        if (trip is null)
            return;
        db.Trips.Remove(trip);
        await db.SaveChangesAsync();
    }

    public async Task<bool> IsSavedAsync(Guid userId, int? destinationId, int? catalogItemId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await FindSaved(db, userId, destinationId, catalogItemId).AnyAsync();
    }

    /// <summary>Saves or removes a place and returns whether it is saved afterwards.</summary>
    public async Task<bool> ToggleSavedAsync(Guid userId, int? destinationId, int? catalogItemId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var existing = await FindSaved(db, userId, destinationId, catalogItemId).SingleOrDefaultAsync();
        if (existing is null)
            db.SavedPlaces.Add(new SavedPlace { UserId = userId, DestinationId = destinationId, CatalogItemId = catalogItemId });
        else
            db.SavedPlaces.Remove(existing);

        await db.SaveChangesAsync();
        return existing is null;
    }

    public async Task<List<SavedPlaceItem>> GetSavedAsync(Guid userId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var saved = await db.SavedPlaces.AsNoTracking()
            .Include(s => s.Destination)
            .Include(s => s.CatalogItem!).ThenInclude(item => item.Destination)
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return saved.Select(s => s.Destination is { } destination
            ? new SavedPlaceItem(s.Id, destination.Name, "Destinations", destination.Region ?? "",
                $"/destinations/{destination.Id}", destination.ImageUrl)
            : new SavedPlaceItem(s.Id, s.CatalogItem!.Name, KindOf(s.CatalogItem), s.CatalogItem.Destination.Name,
                $"/{KindOf(s.CatalogItem).ToLowerInvariant()}?q={Uri.EscapeDataString(s.CatalogItem.Name)}",
                s.CatalogItem.ImageUrl)).ToList();
    }

    public async Task RemoveSavedAsync(Guid userId, int savedPlaceId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        await db.SavedPlaces.Where(s => s.Id == savedPlaceId && s.UserId == userId).ExecuteDeleteAsync();
    }

    public async Task<UserStats> GetStatsAsync(Guid userId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var today = DateOnly.FromDateTime(DateTime.Today);
        var trips = db.Trips.Where(t => t.UserId == userId);
        return new UserStats(
            await trips.CountAsync(t => t.Status == TripStatus.Planned || t.Status == TripStatus.Draft),
            await db.SavedPlaces.CountAsync(s => s.UserId == userId),
            await trips.CountAsync(t => t.Status == TripStatus.Planned && t.StartDate >= today),
            await trips.CountAsync(t => t.Status == TripStatus.Completed));
    }

    private static IQueryable<SavedPlace> FindSaved(
        TripWiseDbContext db, Guid userId, int? destinationId, int? catalogItemId) =>
        db.SavedPlaces.Where(s => s.UserId == userId
            && s.DestinationId == destinationId && s.CatalogItemId == catalogItemId);

    private static string KindOf(TravelCatalogItem item) => item switch
    {
        Hotel => "Hotels",
        Restaurant => "Restaurants",
        _ => "Attractions"
    };

    private static void Validate(DateOnly startDate, int days, int travelers, decimal budget, bool allowPast = false)
    {
        if (!allowPast && startDate < DateOnly.FromDateTime(DateTime.Today))
            throw new InvalidOperationException("Choose a travel date that is not in the past.");
        if (days is < 1 or > 365)
            throw new InvalidOperationException("Trip length must be between 1 and 365 days.");
        if (travelers is < 1 or > 100)
            throw new InvalidOperationException("Travelers must be between 1 and 100.");
        if (budget is <= 0 or > 999_999_999m)
            throw new InvalidOperationException("Enter a budget greater than zero.");
    }
}
