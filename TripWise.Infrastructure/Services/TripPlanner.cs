using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TripWise.Domain;
using TripWise.Infrastructure.Data;

namespace TripWise.Infrastructure.Services;

public sealed record TripRequest(
    int DestinationId, DateOnly StartDate, int Days, int Travelers, decimal Budget,
    bool PrivateCar, bool IncludeTravel, IReadOnlyList<string> Interests);

/// <summary>Everything known about one destination: used by the planner, the guide page and the offline guide.</summary>
public sealed record AreaInfo(
    Destination Destination, IReadOnlyList<TravelCatalogItem> Items, IReadOnlyList<LocalService> Services,
    decimal? RoomEstimate, decimal? MealEstimate, IReadOnlyDictionary<int, int> Popularity)
{
    public IEnumerable<LocalService> Of(LocalServiceType type) => Services.Where(s => s.Type == type);

    public static decimal? PriceOf(TravelCatalogItem item) => CatalogQueries.CurrentPrice(item.PriceEstimates);
}

public sealed record PlanCost(string Name, decimal Amount, string Note);

public sealed record PlanPick(TravelCatalogItem Item, decimal Cost, decimal Score, string Reason, bool Trending);

public sealed record PlanStop(
    int Day, TimeOnly Start, TimeOnly? End, string Title, decimal Cost, string? Note, int? CatalogItemId);

public sealed record TrendingDestination(int Id, string Name, string? ImageUrl, decimal? Rating, int Count);

public sealed class TripPlan
{
    public required TripRequest Request { get; init; }
    public required AreaInfo Area { get; init; }

    /// <summary>The listed hotel that fits, or null when a budget room at the usual local rate is proposed instead.</summary>
    public PlanPick? Hotel { get; set; }
    public string StayName { get; set; } = "";
    public string StayReason { get; set; } = "";
    public decimal RoomRate { get; set; }
    public List<PlanPick> Spots { get; } = [];
    public List<PlanPick> Restaurants { get; } = [];
    public List<PlanCost> Costs { get; } = [];
    public List<string> Tips { get; } = [];
    public List<PlanStop> Stops { get; } = [];
    public decimal MinimumBudget { get; set; }
    public decimal Total => Costs.Sum(c => c.Amount);
    public decimal Remaining => Request.Budget - Total;
    public bool Fits => Remaining >= 0;
}

/// <summary>Proposes a complete trip that stays inside the traveler's budget.</summary>
public sealed class TripPlanner(IDbContextFactory<TripWiseDbContext> contextFactory)
{
    public static readonly IReadOnlyList<string> AllInterests = ["Nature", "History", "Culture", "Adventure", "Food"];

    private static readonly Dictionary<string, string[]> InterestCategories = new()
    {
        ["Nature"] = ["Nature", "Lakes", "Mountains", "Hill Stations", "Desert", "Coastal"],
        ["History"] = ["Historical", "Religious"],
        ["Culture"] = ["Cultural", "City", "Religious"],
        ["Adventure"] = ["Activities", "Mountains"]
    };

    private static readonly Dictionary<string, (double Lat, double Lon)> Origins = new()
    {
        ["Islamabad"] = (33.684, 73.048), ["Lahore"] = (31.549, 74.344), ["Karachi"] = (24.861, 67.010), ["Quetta"] = (30.183, 66.997)
    };

    public async Task<AreaInfo?> GetAreaAsync(int destinationId)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var destination = await db.Destinations.AsNoTracking().SingleOrDefaultAsync(d => d.Id == destinationId && d.IsActive);
        if (destination is null)
            return null;

        var items = await db.TravelCatalogItems.AsNoTracking().Include(i => i.Category).Include(i => i.PriceEstimates)
            .Where(i => i.DestinationId == destinationId && i.IsActive).OrderBy(i => i.Name).ToListAsync();
        var services = await db.LocalServices.AsNoTracking()
            .Where(s => s.DestinationId == destinationId && s.IsActive)
            .OrderBy(s => s.Type).ThenBy(s => s.Rank ?? 100).ThenBy(s => s.Id).ToListAsync();
        var estimates = await db.PriceEstimates.AsNoTracking().Include(p => p.Category)
            .Where(p => p.CategoryId != null && (p.DestinationId == destinationId || p.DestinationId == null)).ToListAsync();

        // Popularity is what travelers actually did in the last 60 days: saved a place or put it in a trip.
        var since = DateTimeOffset.UtcNow.AddDays(-60);
        var saved = await db.SavedPlaces.Where(s => s.CreatedAt >= since && s.CatalogItem!.DestinationId == destinationId)
            .Select(s => new { Id = s.CatalogItemId!.Value, s.UserId }).ToListAsync();
        var planned = await db.TripRecommendations.Where(r => r.CreatedAt >= since && r.CatalogItem.DestinationId == destinationId)
            .Select(r => new { Id = r.CatalogItemId, r.Trip.UserId }).ToListAsync();
        var popularity = saved.Concat(planned).Distinct().GroupBy(p => p.Id).ToDictionary(g => g.Key, g => g.Count());

        decimal? Estimate(string category, PriceUnit unit) =>
            CatalogQueries.CurrentPrice(estimates.Where(p => p.Category!.Name == category && p.Unit == unit && p.DestinationId != null))
            ?? CatalogQueries.CurrentPrice(estimates.Where(p => p.Category!.Name == category && p.Unit == unit && p.DestinationId == null));

        return new AreaInfo(destination, items, services,
            Estimate("Accommodation", PriceUnit.PerNight), Estimate("Dining", PriceUnit.PerPerson), popularity);
    }

    /// <summary>Destinations most saved and planned in the last 60 days.</summary>
    public async Task<List<TrendingDestination>> GetTrendingAsync(int count)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var since = DateTimeOffset.UtcNow.AddDays(-60);
        var trips = await db.Trips.Where(t => t.CreatedAt >= since).GroupBy(t => t.DestinationId)
            .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.Count);
        var saves = await db.SavedPlaces.Where(s => s.CreatedAt >= since)
            .GroupBy(s => s.DestinationId ?? s.CatalogItem!.DestinationId)
            .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.Count);
        var destinations = await db.Destinations.AsNoTracking().Where(d => d.IsActive).ToListAsync();
        return destinations
            .Select(d => new TrendingDestination(d.Id, d.Name, d.ImageUrl, d.Rating, trips.GetValueOrDefault(d.Id) + saves.GetValueOrDefault(d.Id)))
            .OrderByDescending(d => d.Count).ThenByDescending(d => d.Rating).Take(count).ToList();
    }

    public async Task<TripPlan> PlanAsync(TripRequest request)
    {
        if (request.Days is < 1 or > 14)
            throw new InvalidOperationException("Choose a trip of 1 to 14 days.");
        if (request.Travelers is < 1 or > 15)
            throw new InvalidOperationException("Choose between 1 and 15 travelers.");
        if (request.Budget is < 1 or > 99_999_999m)
            throw new InvalidOperationException("Enter your total budget in rupees.");
        if (request.StartDate < DateOnly.FromDateTime(DateTime.Today))
            throw new InvalidOperationException("Choose a start date that is not in the past.");

        var area = await GetAreaAsync(request.DestinationId)
            ?? throw new InvalidOperationException("Choose a destination.");
        if (area.RoomEstimate is null || area.MealEstimate is null)
            throw new InvalidOperationException(
                $"We don't have typical room and meal prices for {area.Destination.Name} yet, so a budget can't be worked out.");

        await using var db = await contextFactory.CreateDbContextAsync();
        var rules = await db.RecommendationRules.AsNoTracking().Include(r => r.Category)
            .Where(r => r.IsActive && (r.DestinationId == null || r.DestinationId == request.DestinationId)).ToListAsync();
        return Build(request, area, rules);
    }

    internal static TripPlan Build(TripRequest request, AreaInfo area, IReadOnlyList<RecommendationRule> rules)
    {
        var plan = new TripPlan { Request = request, Area = area };
        var (days, people, budget) = (request.Days, request.Travelers, request.Budget);
        var nights = days - 1;
        var rooms = (people + 1) / 2;
        var room = area.RoomEstimate!.Value;
        var meal = area.MealEstimate!.Value;

        var transport = area.Items.OfType<Transportation>().Where(t => AreaInfo.PriceOf(t) is not null).ToList();
        var route = transport.Where(t => !t.IsLocal && t.IsPublicTransport).MinBy(t => AreaInfo.PriceOf(t));
        var shared = transport.Where(t => t.IsLocal && t.IsPublicTransport).MinBy(t => AreaInfo.PriceOf(t));
        var car = transport.Where(t => t.IsLocal && !t.IsPublicTransport).MinBy(t => AreaInfo.PriceOf(t));
        var useCar = request.PrivateCar && car is not null;

        decimal TravelCost(bool byCar) => byCar || !request.IncludeTravel || route is null ? 0 : AreaInfo.PriceOf(route)!.Value * 2 * people;
        decimal LocalPerDay(bool byCar) => byCar
            ? AreaInfo.PriceOf(car!)!.Value * Math.Ceiling(people / (decimal)(car!.Capacity ?? 4))
            : (shared is null ? 0 : AreaInfo.PriceOf(shared)!.Value * people);
        decimal BaseCost(int forDays, bool byCar) =>
            room * rooms * (forDays - 1) + meal * 3 * forDays * people + LocalPerDay(byCar) * forDays + TravelCost(byCar);

        // The essentials come first. Whatever is left pays for upgrades, sights and food experiences.
        plan.MinimumBudget = BaseCost(days, false);
        var left = budget - BaseCost(days, useCar);
        var reserve = Math.Round(budget * 0.05m);

        decimal Cap(string category, decimal fallback) =>
            budget * (rules.Where(r => r.Category.Name == category && r.MaximumBudgetPercent != null)
                .OrderByDescending(r => r.DestinationId != null).ThenBy(r => r.Priority).FirstOrDefault()?.MaximumBudgetPercent ?? fallback) / 100;

        // Where to stay: the best listed hotel within its share of the budget, otherwise a budget room.
        plan.RoomRate = room;
        plan.StayName = $"Budget room in {area.Destination.Name}";
        plan.StayReason = "Listed hotels don't fit this budget, so the plan uses the usual rate for a simple double room. Ask for the price at the guest houses below.";
        if (nights > 0)
        {
            var best = area.Items.OfType<Hotel>()
                .Select(h => (Hotel: h, Rate: AreaInfo.PriceOf(h)))
                .Where(h => h.Rate is { } rate && rate * rooms * nights <= Cap("Accommodation", 45)
                    && (rate - room) * rooms * nights <= Math.Max(0, left - reserve) * 0.7m)
                .OrderByDescending(h => h.Hotel.StarRating).ThenBy(h => h.Rate).FirstOrDefault();
            if (best.Hotel is not null)
            {
                var rate = best.Rate!.Value;
                left -= (rate - room) * rooms * nights;
                plan.RoomRate = rate;
                plan.StayName = best.Hotel.Name;
                plan.StayReason = $"The best-rated listed hotel that keeps your stay within {Cap("Accommodation", 45) / budget:P0} of the budget.";
                plan.Hotel = new PlanPick(best.Hotel, rate * rooms * nights, 100, plan.StayReason, area.Popularity.ContainsKey(best.Hotel.Id));
            }
            else if (!area.Items.OfType<Hotel>().Any())
                plan.StayReason = "The plan uses the usual rate for a simple double room. Ask for the price at the guest houses below.";
        }

        var hours = useCar || request.IncludeTravel ? TravelHours(route, area.Destination) : 0;
        var travels = hours > 0;
        var slots = Slots(days, hours);
        var foodBudget = Cap("Dining", 35) - meal * 3 * days * people;

        void AddRestaurants()
        {
            var limit = request.Interests.Contains("Food") ? days : 1;
            foreach (var pick in area.Items.OfType<Restaurant>()
                .Select(r => (Item: r, Price: AreaInfo.PriceOf(r))).Where(r => r.Price is not null)
                .OrderByDescending(r => area.Popularity.GetValueOrDefault(r.Item.Id)).ThenByDescending(r => r.Item.Rating ?? 0).ThenBy(r => r.Price))
            {
                // A restaurant dinner replaces one simple meal that is already in the budget.
                var extra = Math.Max(0, (pick.Price!.Value - meal) * people);
                if (plan.Restaurants.Count >= limit || extra > left - reserve || extra > foodBudget)
                    continue;
                left -= extra;
                foodBudget -= extra;
                plan.Restaurants.Add(new PlanPick(pick.Item, extra, 80, $"{pick.Item.CuisineType}, about PKR {pick.Price:N0} per person.",
                    area.Popularity.ContainsKey(pick.Item.Id)));
            }
        }

        void AddSpots()
        {
            var free = slots.Count;
            var longDays = slots.GroupBy(s => s.Day).Count(g => g.Count() == 3);
            var ranked = area.Items.Where(i => i is Attraction or Activity)
                .Select(i => Score(i, request, area)).Where(p => p is not null).Select(p => p!)
                .OrderByDescending(p => p.Score).ThenBy(p => p.Cost).ToList();
            foreach (var pick in ranked)
            {
                var isLong = IsLong(pick.Item);
                if (free < (isLong ? 2 : 1) || (isLong && longDays == 0) || pick.Cost > Math.Max(0, left - reserve))
                    continue;
                left -= pick.Cost;
                free -= isLong ? 2 : 1;
                if (isLong)
                    longDays--;
                plan.Spots.Add(pick);
            }
        }

        if (request.Interests.Contains("Food"))
        {
            AddRestaurants();
            AddSpots();
        }
        else
        {
            AddSpots();
            AddRestaurants();
        }

        if (nights > 0)
            plan.Costs.Add(new("Accommodation", plan.RoomRate * rooms * nights, $"{nights} night(s), {rooms} room(s) at PKR {plan.RoomRate:N0}"));
        plan.Costs.Add(new("Food", meal * 3 * days * people + plan.Restaurants.Sum(r => r.Cost),
            $"3 meals a day at about PKR {meal:N0}" + (plan.Restaurants.Count > 0 ? $", plus {plan.Restaurants.Count} restaurant dinner(s)" : "")));
        if (useCar)
            plan.Costs.Add(new("Car with driver", LocalPerDay(true) * days, $"{days} day(s), including the drive there"));
        else
        {
            if (TravelCost(false) > 0)
                plan.Costs.Add(new("Getting there and back", TravelCost(false), $"{route!.Name}, PKR {AreaInfo.PriceOf(route):N0} each way per person"));
            if (LocalPerDay(false) > 0)
                plan.Costs.Add(new("Local transport", LocalPerDay(false) * days, "Shared vans and buses"));
        }
        if (plan.Spots.Sum(s => s.Cost) is > 0 and var tickets)
            plan.Costs.Add(new("Tickets and activities", tickets, string.Join(", ", plan.Spots.Where(s => s.Cost > 0).Select(s => s.Item.Name))));

        AddStops(plan, slots, route, hours, useCar, meal * people, LocalPerDay(useCar), rooms);
        AddTips(plan, area, useCar, travels ? hours : 0, BaseCost);
        return plan;
    }

    private static PlanPick? Score(TravelCatalogItem item, TripRequest request, AreaInfo area)
    {
        var reasons = new List<string>();
        var score = 20m;
        var kind = item is Activity ? "Activities" : item.Category.Name;
        var matched = request.Interests.Where(i => InterestCategories.TryGetValue(i, out var names) && names.Contains(kind)).ToList();
        if (matched.Count > 0)
        {
            score += 40;
            reasons.Add($"matches your interest in {string.Join(" and ", matched).ToLowerInvariant()}");
        }

        if (item is Attraction attraction && InSeason(attraction.BestTimeToVisit, request.StartDate) is { } inSeason)
        {
            // Mountain roads, lakes and meadows can be closed or unsafe out of season; city sights stay open.
            if (!inSeason && kind is ("Mountains" or "Lakes" or "Nature"))
                return null;
            if (inSeason)
            {
                score += 10;
                reasons.Add(attraction.BestTimeToVisit == "Year-round" ? "good all year" : "in season");
            }
        }
        else if (item is Activity && InSeason(area.Destination.BestSeason, request.StartDate) == false)
            return null;

        var popularity = area.Popularity.GetValueOrDefault(item.Id);
        if (popularity > 0)
        {
            score += Math.Min(20, 8 + popularity * 4);
            reasons.Add($"picked by {popularity} TripWise traveler(s) recently");
        }

        if (Distance(area.Destination.Latitude, area.Destination.Longitude, item.Latitude, item.Longitude) is { } km && km < 15)
        {
            score += 5;
            reasons.Add("close to town");
        }

        var price = AreaInfo.PriceOf(item);
        if (price == 0)
        {
            score += 5;
            reasons.Add("free");
        }

        var reason = reasons.Count == 0 ? "One of the main sights here." : string.Join(", ", reasons) + ".";
        return new PlanPick(item, (price ?? 0) * request.Travelers, Math.Min(score, 100),
            char.ToUpperInvariant(reason[0]) + reason[1..] + (price is null ? " Entry price not known." : ""), popularity > 0);
    }

    private static bool IsLong(TravelCatalogItem item) => item is Activity { DurationMinutes: > 240 };

    private static readonly (TimeOnly Start, TimeOnly End) Morning = (new(9, 30), new(12, 0));
    private static readonly (TimeOnly Start, TimeOnly End) Afternoon = (new(14, 0), new(16, 30));
    private static readonly (TimeOnly Start, TimeOnly End) Evening = (new(17, 0), new(18, 30));

    /// <summary>Sightseeing times left once travel on the first and last day is taken out.</summary>
    private static List<(int Day, TimeOnly Start, TimeOnly End)> Slots(int days, double hours)
    {
        var slots = new List<(int, TimeOnly, TimeOnly)>();
        for (var day = 1; day <= days; day++)
        {
            var arriving = day == 1 && hours > 0;
            var leaving = day == days && hours > 0;
            if (hours <= 3 ? !arriving : !arriving && !leaving)
                slots.Add((day, Morning.Start, Morning.End));
            if ((!arriving || hours <= 3) && (!leaving || (days == 1 && hours <= 3)))
                slots.Add((day, Afternoon.Start, Afternoon.End));
            if ((!arriving || hours <= 6) && !leaving)
                slots.Add((day, Evening.Start, Evening.End));
        }
        return slots;
    }

    private static void AddStops(
        TripPlan plan, List<(int Day, TimeOnly Start, TimeOnly End)> slots, Transportation? route, double hours,
        bool useCar, decimal mealCost, decimal localPerDay, int rooms)
    {
        var (area, days) = (plan.Area, plan.Request.Days);
        var stops = plan.Stops;
        var town = area.Destination.Name;

        // Full-day activities take a morning and an afternoon on a day without travel.
        foreach (var pick in plan.Spots.Where(p => IsLong(p.Item)))
        {
            var day = slots.GroupBy(s => s.Day).First(g => g.Count() == 3).Key;
            slots.RemoveAll(s => s.Day == day && s.Start < Evening.Start);
            stops.Add(new(day, Morning.Start, Afternoon.End, pick.Item.Name, pick.Cost, Shorten(pick.Item.Description), pick.Item.Id));
        }

        // The rest are visited nearest-first so that each day stays in one part of the area.
        var remaining = plan.Spots.Where(p => !IsLong(p.Item)).ToList();
        var (lat, lon) = (area.Destination.Latitude, area.Destination.Longitude);
        foreach (var slot in slots)
        {
            if (remaining.Count == 0)
                break;
            var next = remaining.MinBy(p => Distance(lat, lon, p.Item.Latitude, p.Item.Longitude) ?? 1000)!;
            remaining.Remove(next);
            if (next.Item.Latitude is not null)
                (lat, lon) = (next.Item.Latitude, next.Item.Longitude);
            stops.Add(new(slot.Day, slot.Start, slot.End, next.Item.Name, next.Cost, Shorten(next.Item.Description), next.Item.Id));
        }

        // Say so when a day has time left but nothing suitable to fill it.
        foreach (var free in slots.GroupBy(s => s.Day).Where(g => stops.All(s => s.Day != g.Key)).Select(g => g.First()))
            stops.Add(new(free.Day, free.Start, free.End, $"Free time in {town}", 0, "Explore the bazaar, or ask your host about short walks nearby.", null));

        var foods = area.Of(LocalServiceType.LocalFood).ToList();
        var dinners = new Queue<PlanPick>(plan.Restaurants);
        for (var day = 1; day <= days; day++)
        {
            var arriving = day == 1 && hours > 0;
            var leaving = day == days && hours > 0;
            stops.Add(new(day, arriving ? new(7, 0) : new(8, 15), arriving ? new(7, 45) : new(9, 0), "Breakfast", mealCost, null, null));
            if (localPerDay > 0)
                stops.Add(new(day, arriving ? new(7, 45) : new(9, 0), null, useCar ? "Car with driver for the day" : "Local transport for the day", localPerDay, null, null));

            if (arriving)
            {
                var start = new TimeOnly(8, 0);
                stops.Add(new(day, start, Arrival(start, hours), $"Travel to {town}",
                    useCar || route is null ? 0 : AreaInfo.PriceOf(route)!.Value * plan.Request.Travelers,
                    $"{(useCar || route is null ? "By car" : route.Name)}, roughly {Math.Ceiling(hours):0} hours. Check road conditions before you leave.", useCar ? null : route?.Id));
            }

            stops.Add(new(day, new(12, 45), new(13, 45), (arriving || leaving) && hours > 4 ? "Lunch on the way" : "Lunch", mealCost,
                (arriving || leaving) && hours > 4 ? null : Food((day - 1) * 2), null));

            if (leaving)
            {
                var start = days == 1 ? new TimeOnly(17, 0) : hours <= 3 ? new TimeOnly(14, 30) : new TimeOnly(9, 30);
                stops.Add(new(day, start, Arrival(start, hours), "Return journey",
                    useCar || route is null ? 0 : AreaInfo.PriceOf(route)!.Value * plan.Request.Travelers, null, useCar ? null : route?.Id));
            }

            var late = arriving && hours > 10;
            var restaurant = leaving || late ? null : dinners.TryDequeue(out var dinner) ? dinner : null;
            stops.Add(new(day, new(19, 30), new(20, 30),
                leaving || late ? "Dinner on the way" : restaurant is null ? "Dinner" : $"Dinner at {restaurant.Item.Name}",
                mealCost + (restaurant?.Cost ?? 0), restaurant?.Reason ?? (leaving || late ? null : Food((day - 1) * 2 + 1)), restaurant?.Item.Id));

            if (day < days)
                stops.Add(new(day, new(21, 0), null, $"Overnight: {plan.StayName}", plan.RoomRate * rooms, null, plan.Hotel?.Item.Id));
        }

        // Dinners that could not be placed on a day with an evening in town are taken back out of the budget.
        foreach (var unused in plan.Restaurants.Where(r => stops.All(s => s.CatalogItemId != r.Item.Id)).ToList())
        {
            plan.Restaurants.Remove(unused);
            var index = plan.Costs.FindIndex(c => c.Name == "Food");
            var food = plan.Costs[index];
            plan.Costs[index] = food with
            {
                Amount = food.Amount - unused.Cost,
                Note = food.Note.Split(", plus")[0] + (plan.Restaurants.Count > 0 ? $", plus {plan.Restaurants.Count} restaurant dinner(s)" : "")
            };
        }

        stops.Sort((a, b) => (a.Day, a.Start).CompareTo((b.Day, b.Start)));

        string? Food(int index) => foods.Count == 0 ? null : $"Local taste to look for: {foods[index % foods.Count].Name}.";
    }

    private static void AddTips(TripPlan plan, AreaInfo area, bool useCar, double hours, Func<int, bool, decimal> baseCost)
    {
        var request = plan.Request;
        if (!plan.Fits)
        {
            if (useCar && baseCost(request.Days, false) <= request.Budget)
                plan.Tips.Add($"Public transport would bring the total down to about PKR {baseCost(request.Days, false):N0}, which fits your budget.");
            var shorter = Enumerable.Range(1, request.Days - 1).Reverse().FirstOrDefault(d => baseCost(d, useCar) <= request.Budget);
            if (shorter > 0)
                plan.Tips.Add($"A {shorter}-day trip costs about PKR {baseCost(shorter, useCar):N0} and fits your budget.");
            plan.Tips.Add($"For all {request.Days} day(s), plan on at least PKR {plan.MinimumBudget:N0} using public transport and a budget room.");
        }

        if (InSeason(area.Destination.BestSeason, request.StartDate) == false)
            plan.Tips.Add($"The best season for {area.Destination.Name} is {area.Destination.BestSeason}. Some roads and sights may be closed on your dates, so sights that depend on the season were left out.");
        if (hours > 6 && request.Days < 4)
            plan.Tips.Add($"Getting there takes roughly {Math.Ceiling(hours):0} hours each way. A longer trip gives you more time to see the place.");
        if (plan.Fits && plan.Remaining > 0)
        {
            // Money that no listed place could use is still useful to know about when booking a room.
            var perNight = plan.Hotel is null && request.Days > 1
                ? Math.Floor((plan.Remaining - request.Budget * 0.05m) / (request.Days - 1) / ((request.Travelers + 1) / 2) / 500) * 500 : 0;
            if (perNight >= 1000)
                plan.Tips.Add($"You have room for a better stay: up to about PKR {plan.RoomRate + perNight:N0} a night per room.");
            plan.Tips.Add($"Keep the remaining PKR {plan.Remaining:N0} in cash for emergencies. Card machines and ATMs are not reliable everywhere.");
        }
    }

    /// <summary>Rough travel time from the straight-line distance; mountain roads are longer and slower than motorways.</summary>
    private static double TravelHours(Transportation? route, Destination destination)
    {
        if (route is null || destination.Latitude is null)
            return 0;
        var origin = Origins.FirstOrDefault(o => route.Name.StartsWith(o.Key, StringComparison.OrdinalIgnoreCase)).Value;
        if (origin == default)
            return 4;
        var km = Distance(origin.Lat, origin.Lon, destination.Latitude, destination.Longitude)!.Value;
        var mountains = destination.Latitude > 33.8 || AltitudeOf(destination) >= 1200;
        return Math.Max(1, mountains ? km * 1.6 / 38 : km * 1.3 / 65);
    }

    private static int AltitudeOf(Destination destination) =>
        destination.Altitude is { Length: > 0 } text && char.IsDigit(text[0])
        && int.TryParse(string.Concat(text.TakeWhile(c => char.IsDigit(c) || c == ',').Where(char.IsDigit)), out var metres) ? metres : 0;

    private static TimeOnly? Arrival(TimeOnly start, double hours) =>
        start.Hour + hours < 23 ? start.AddHours(Math.Ceiling(hours * 2) / 2) : null;

    internal static bool? InSeason(string? season, DateOnly date)
    {
        if (string.IsNullOrWhiteSpace(season))
            return null;
        if (season.Contains("year", StringComparison.OrdinalIgnoreCase))
            return true;
        var months = season.Split('-', '–').Select(part => Array.FindIndex(CultureInfo.InvariantCulture.DateTimeFormat.MonthNames,
            name => part.Trim().Length > 2 && name.StartsWith(part.Trim(), StringComparison.OrdinalIgnoreCase)) + 1).ToArray();
        if (months.Length != 2 || months.Contains(0))
            return null;
        return months[0] <= months[1]
            ? date.Month >= months[0] && date.Month <= months[1]
            : date.Month >= months[0] || date.Month <= months[1];
    }

    internal static double? Distance(double? lat1, double? lon1, double? lat2, double? lon2)
    {
        if (lat1 is null || lon1 is null || lat2 is null || lon2 is null)
            return null;
        var toRadians = Math.PI / 180;
        var x = (lon2.Value - lon1.Value) * toRadians * Math.Cos((lat1.Value + lat2.Value) / 2 * toRadians);
        var y = (lat2.Value - lat1.Value) * toRadians;
        return Math.Sqrt(x * x + y * y) * 6371;
    }

    private static string? Shorten(string? text) =>
        text is { Length: > 300 } ? text[..297] + "..." : text;
}
