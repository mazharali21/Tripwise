using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using TripWise.Domain;
using TripWise.Infrastructure.Data;

namespace TripWise.Infrastructure.Services;

public sealed record LookupItem(int Id, string Name);

/// <summary>A problem the admin can act on; the message is safe to show in the UI.</summary>
public sealed class AdminOperationException(string message) : Exception(message);

/// <summary>Database-backed CRUD for every admin module.</summary>
public sealed class AdminCatalogService(IDbContextFactory<TripWiseDbContext> contextFactory)
{
    /// <summary>Categories assigned automatically by item type, so they are not offered for destinations and attractions.</summary>
    public static readonly IReadOnlyDictionary<string, string> TypeCategories = new Dictionary<string, string>
    {
        [AdminModules.Hotels] = "Accommodation",
        [AdminModules.Restaurants] = "Dining",
        [AdminModules.Transportation] = "Transport",
        [AdminModules.Activities] = "Activities"
    };

    public async Task<List<LookupItem>> GetDestinationOptionsAsync()
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Destinations.OrderBy(d => d.Name).Select(d => new LookupItem(d.Id, d.Name)).ToListAsync();
    }

    public async Task<List<LookupItem>> GetCategoryOptionsAsync()
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Categories.OrderBy(c => c.Name).Select(c => new LookupItem(c.Id, c.Name)).ToListAsync();
    }

    public async Task<Dictionary<string, int>> GetCountsAsync()
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return new Dictionary<string, int>
        {
            [AdminModules.Users] = await db.Users.CountAsync(),
            [AdminModules.Destinations] = await db.Destinations.CountAsync(),
            [AdminModules.Hotels] = await db.Hotels.CountAsync(),
            [AdminModules.Restaurants] = await db.Restaurants.CountAsync(),
            [AdminModules.Attractions] = await db.Attractions.CountAsync(),
            [AdminModules.Transportation] = await db.Transportation.CountAsync(),
            [AdminModules.Activities] = await db.Activities.CountAsync(),
            [AdminModules.LocalServices] = await db.LocalServices.CountAsync(),
            [AdminModules.Pricing] = await db.PriceEstimates.CountAsync(),
            [AdminModules.Categories] = await db.Categories.CountAsync(),
            [AdminModules.Recommendations] = await db.RecommendationRules.CountAsync()
        };
    }

    public async Task<List<ApplicationUser>> GetRecentUsersAsync(int count)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Users.AsNoTracking().OrderByDescending(u => u.CreatedAt).Take(count).ToListAsync();
    }

    public async Task<List<Destination>> GetRecentDestinationsAsync(int count)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.Destinations.AsNoTracking().OrderByDescending(d => d.Id).Take(count).ToListAsync();
    }

    public async Task<List<TravelCatalogItem>> GetRecentItemsAsync(int count)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return await db.TravelCatalogItems.AsNoTracking().Include(i => i.Destination)
            .OrderByDescending(i => i.Id).Take(count).ToListAsync();
    }

    public async Task<List<AdminEntry>> ListAsync(string module)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        return module switch
        {
            AdminModules.Users => await db.Users.OrderBy(u => u.FirstName).Select(u => new AdminEntry
            {
                Module = module,
                Key = u.Id.ToString(),
                Name = (u.FirstName + " " + u.LastName).Trim(),
                Email = u.Email ?? "",
                Phone = u.PhoneNumber,
                IsActive = u.IsActive,
                Label = db.UserRoles.Where(ur => ur.UserId == u.Id)
                    .Join(db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name).OrderBy(name => name).FirstOrDefault() ?? "No role",
                Description = db.Trips.Count(t => t.UserId == u.Id) + " trip(s)"
            }).ToListAsync(),
            AdminModules.Destinations => await db.Destinations.OrderBy(d => d.Name).Select(d => new AdminEntry
            {
                Module = module,
                Key = d.Id.ToString(),
                Name = d.Name,
                Region = d.Region,
                CategoryId = d.CategoryId,
                Label = d.Category != null ? d.Category.Name : "",
                Description = d.Description,
                ImageUrl = d.ImageUrl,
                Rating = d.Rating,
                Season = d.BestSeason,
                Duration = d.IdealDuration,
                Altitude = d.Altitude,
                Latitude = d.Latitude,
                Longitude = d.Longitude,
                Price = d.EstimatedCost,
                IsActive = d.IsActive
            }).ToListAsync(),
            AdminModules.Categories => await db.Categories.OrderBy(c => c.Name).Select(c => new AdminEntry
            {
                Module = module,
                Key = c.Id.ToString(),
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive,
                Label = c.CatalogItems.Count + c.Destinations.Count + " record(s)"
            }).ToListAsync(),
            AdminModules.Pricing => (await db.PriceEstimates.AsNoTracking()
                    .Include(p => p.Category).Include(p => p.Destination)
                    .Include(p => p.CatalogItem!).ThenInclude(i => i.Destination)
                    .Include(p => p.CatalogItem!).ThenInclude(i => i.Category)
                    .ToListAsync())
                .Select(ToEntry).OrderBy(e => e.Name).ToList(),
            AdminModules.Recommendations => await db.RecommendationRules.OrderBy(r => r.Priority).Select(r => new AdminEntry
            {
                Module = module,
                Key = r.Id.ToString(),
                Name = r.Name,
                Description = r.Description,
                CategoryId = r.CategoryId,
                Label = r.Category.Name,
                DestinationId = r.DestinationId,
                DestinationName = r.Destination != null ? r.Destination.Name : "All destinations",
                MinPercent = r.MinimumBudgetPercent,
                MaxPercent = r.MaximumBudgetPercent,
                IsActive = r.IsActive
            }).ToListAsync(),
            AdminModules.LocalServices => await db.LocalServices.OrderBy(s => s.Destination.Name).ThenBy(s => s.Type).ThenBy(s => s.Rank)
                .Select(s => new AdminEntry
                {
                    Module = module,
                    Key = s.Id.ToString(),
                    Name = s.Name,
                    Description = s.Description,
                    DestinationId = s.DestinationId,
                    DestinationName = s.Destination.Name,
                    ServiceType = s.Type,
                    Label = ServiceTypeName(s.Type),
                    Phone = s.Phone,
                    Address = s.Address,
                    Latitude = s.Latitude,
                    Longitude = s.Longitude,
                    Rank = s.Rank,
                    SignalPercent = s.SignalPercent,
                    Source = s.Source,
                    IsActive = s.IsActive
                }).ToListAsync(),
            _ when AdminModules.IsCatalogItem(module) => (await ItemSet(db, module).AsNoTracking()
                    .Include(i => i.Destination).Include(i => i.Category).Include(i => i.PriceEstimates)
                    .OrderBy(i => i.Name).ToListAsync())
                .Select(item => ToEntry(module, item)).ToList(),
            _ => []
        };
    }

    public async Task SaveAsync(AdminEntry entry)
    {
        var problems = new List<ValidationResult>();
        if (!Validator.TryValidateObject(entry, new ValidationContext(entry), problems, validateAllProperties: true))
            throw new AdminOperationException(problems[0].ErrorMessage ?? "Check the form and try again.");

        await using var db = await contextFactory.CreateDbContextAsync();
        switch (entry.Module)
        {
            case AdminModules.Users: await SaveUserAsync(db, entry); break;
            case AdminModules.Destinations: await SaveDestinationAsync(db, entry); break;
            case AdminModules.Categories: await SaveCategoryAsync(db, entry); break;
            case AdminModules.Pricing: await SavePriceAsync(db, entry); break;
            case AdminModules.Recommendations: await SaveRuleAsync(db, entry); break;
            case AdminModules.LocalServices: await SaveServiceAsync(db, entry); break;
            default: await SaveItemAsync(db, entry); break;
        }

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (exception.InnerException is MySqlConnector.MySqlException { ErrorCode: MySqlConnector.MySqlErrorCode.DuplicateKeyEntry })
        {
            throw new AdminOperationException("A record with these details already exists.");
        }
    }

    public async Task SetActiveAsync(string module, string key, bool isActive)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        if (module == AdminModules.Users)
        {
            var user = await db.Users.FindAsync(Guid.Parse(key)) ?? throw Missing();
            if (!isActive && await IsAdminAsync(db, user.Id))
                throw new AdminOperationException("Admin accounts cannot be deactivated here.");
            user.IsActive = isActive;
            user.SecurityStamp = Guid.NewGuid().ToString(); // ends existing sessions
        }
        else if (module == AdminModules.Destinations)
            (await FindAsync(db.Destinations, key)).IsActive = isActive;
        else if (module == AdminModules.Categories)
            (await FindAsync(db.Categories, key)).IsActive = isActive;
        else if (module == AdminModules.Recommendations)
            (await FindAsync(db.RecommendationRules, key)).IsActive = isActive;
        else if (module == AdminModules.LocalServices)
            (await FindAsync(db.LocalServices, key)).IsActive = isActive;
        else if (AdminModules.IsCatalogItem(module))
            (await FindAsync(db.TravelCatalogItems, key)).IsActive = isActive;

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(string module, string key)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        switch (module)
        {
            case AdminModules.Destinations:
                var destination = await FindAsync(db.Destinations, key);
                if (await db.TravelCatalogItems.AnyAsync(i => i.DestinationId == destination.Id)
                    || await db.Trips.AnyAsync(t => t.DestinationId == destination.Id))
                    throw new AdminOperationException(
                        "This destination has hotels, attractions, trips or other records linked to it. Remove those first, or set it to Inactive to hide it.");
                db.SavedPlaces.RemoveRange(db.SavedPlaces.Where(s => s.DestinationId == destination.Id));
                db.Destinations.Remove(destination);
                break;
            case AdminModules.Categories:
                var category = await FindAsync(db.Categories, key);
                if (TypeCategories.Values.Contains(category.Name))
                    throw new AdminOperationException("This category is required by the system and cannot be deleted.");
                db.Categories.Remove(category);
                break;
            case AdminModules.Pricing:
                db.PriceEstimates.Remove(await FindAsync(db.PriceEstimates, key));
                break;
            case AdminModules.Recommendations:
                db.RecommendationRules.Remove(await FindAsync(db.RecommendationRules, key));
                break;
            case AdminModules.LocalServices:
                db.LocalServices.Remove(await FindAsync(db.LocalServices, key));
                break;
            case AdminModules.Users:
                throw new AdminOperationException("Accounts cannot be deleted. Deactivate the account instead.");
            default:
                var item = await FindAsync(db.TravelCatalogItems, key);
                db.PriceEstimates.RemoveRange(db.PriceEstimates.Where(p => p.CatalogItemId == item.Id));
                db.SavedPlaces.RemoveRange(db.SavedPlaces.Where(s => s.CatalogItemId == item.Id));
                db.TravelCatalogItems.Remove(item);
                break;
        }

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (exception.InnerException is MySqlConnector.MySqlException { ErrorCode: MySqlConnector.MySqlErrorCode.RowIsReferenced2 })
        {
            throw new AdminOperationException("This record is used by other records. Set it to Inactive instead.");
        }
    }

    private static async Task SaveUserAsync(TripWiseDbContext db, AdminEntry entry)
    {
        if (entry.Key.Length == 0)
            throw new AdminOperationException("New accounts are created through the registration page.");

        var user = await db.Users.FindAsync(Guid.Parse(entry.Key)) ?? throw Missing();
        var parts = entry.Name.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        user.FirstName = parts[0];
        user.LastName = parts.Length > 1 ? parts[1] : "";
        user.PhoneNumber = Clean(entry.Phone);
    }

    private static async Task SaveDestinationAsync(TripWiseDbContext db, AdminEntry entry)
    {
        var destination = await FindOrAddAsync(db.Destinations, entry.Key, () => new Destination { CountryCode = "PK" });
        destination.Name = entry.Name.Trim();
        destination.Region = Clean(entry.Region);
        destination.CategoryId = entry.CategoryId;
        destination.Description = Clean(entry.Description);
        destination.ImageUrl = Clean(entry.ImageUrl);
        destination.Rating = entry.Rating;
        destination.BestSeason = Clean(entry.Season);
        destination.IdealDuration = Clean(entry.Duration);
        destination.Altitude = Clean(entry.Altitude);
        destination.Latitude = entry.Latitude;
        destination.Longitude = entry.Longitude;
        destination.EstimatedCost = entry.Price ?? 0;
        destination.IsActive = entry.IsActive;
    }

    private static async Task SaveCategoryAsync(TripWiseDbContext db, AdminEntry entry)
    {
        var category = await FindOrAddAsync(db.Categories, entry.Key, () => new Category());
        var name = entry.Name.Trim();
        if (category.Name != name && TypeCategories.Values.Contains(category.Name))
            throw new AdminOperationException("This category is required by the system and cannot be renamed.");
        category.Name = name;
        category.Description = Clean(entry.Description);
        category.IsActive = entry.IsActive;
    }

    private static async Task SavePriceAsync(TripWiseDbContext db, AdminEntry entry)
    {
        var price = await FindOrAddAsync(db.PriceEstimates, entry.Key, () => new PriceEstimate
        {
            CurrencyCode = "PKR",
            EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(5))
        });
        price.Amount = entry.Price ?? 0;
        price.UpdatedAt = DateTimeOffset.UtcNow;
        if (price.CatalogItemId is null)
        {
            price.CategoryId = entry.CategoryId;
            price.DestinationId = entry.DestinationId;
            price.Unit = entry.Unit;
        }
    }

    private static async Task SaveRuleAsync(TripWiseDbContext db, AdminEntry entry)
    {
        var rule = await FindOrAddAsync(db.RecommendationRules, entry.Key, () => new RecommendationRule());
        rule.Name = entry.Name.Trim();
        rule.Description = Clean(entry.Description);
        rule.CategoryId = entry.CategoryId!.Value;
        rule.DestinationId = entry.DestinationId;
        rule.MinimumBudgetPercent = entry.MinPercent;
        rule.MaximumBudgetPercent = entry.MaxPercent;
        rule.IsActive = entry.IsActive;
    }

    private static async Task SaveServiceAsync(TripWiseDbContext db, AdminEntry entry)
    {
        var service = await FindOrAddAsync(db.LocalServices, entry.Key, () => new LocalService());
        service.Name = entry.Name.Trim();
        service.DestinationId = entry.DestinationId!.Value;
        service.Type = entry.ServiceType;
        service.Description = Clean(entry.Description);
        service.Phone = Clean(entry.Phone);
        service.Address = Clean(entry.Address);
        service.Latitude = entry.Latitude;
        service.Longitude = entry.Longitude;
        service.Rank = entry.Rank;
        service.SignalPercent = entry.ServiceType == LocalServiceType.MobileNetwork ? entry.SignalPercent : null;
        service.Source = Clean(entry.Source);
        service.IsActive = entry.IsActive;
    }

    public static string ServiceTypeName(LocalServiceType type) => type switch
    {
        LocalServiceType.MobileNetwork => "Mobile network",
        LocalServiceType.FuelStation => "Fuel station",
        LocalServiceType.Medical => "Hospital or clinic",
        LocalServiceType.GuestHouse => "Guest house (no price)",
        LocalServiceType.Eatery => "Place to eat (no price)",
        LocalServiceType.LocalFood => "Local dish",
        _ => type.ToString()
    };

    private static async Task SaveItemAsync(TripWiseDbContext db, AdminEntry entry)
    {
        TravelCatalogItem item;
        if (entry.Key.Length == 0)
        {
            item = entry.Module switch
            {
                AdminModules.Hotels => new Hotel(),
                AdminModules.Restaurants => new Restaurant(),
                AdminModules.Attractions => new Attraction(),
                AdminModules.Transportation => new Transportation(),
                AdminModules.Activities => new Activity(),
                _ => throw Missing()
            };
            db.Add(item);
        }
        else
        {
            var id = int.Parse(entry.Key);
            item = await ItemSet(db, entry.Module).Include(i => i.PriceEstimates).SingleOrDefaultAsync(i => i.Id == id)
                ?? throw Missing();
        }

        item.Name = entry.Name.Trim();
        item.DestinationId = entry.DestinationId!.Value;
        item.Description = Clean(entry.Description);
        item.Address = Clean(entry.Address);
        item.ImageUrl = Clean(entry.ImageUrl);
        item.Latitude = entry.Latitude;
        item.Longitude = entry.Longitude;
        item.IsActive = entry.IsActive;
        if (TypeCategories.TryGetValue(entry.Module, out var categoryName))
            item.Category = await db.Categories.SingleOrDefaultAsync(c => c.Name == categoryName)
                ?? new Category { Name = categoryName };
        else
            item.CategoryId = entry.CategoryId!.Value;

        var unit = PriceUnit.PerPerson;
        switch (item)
        {
            case Hotel hotel:
                hotel.StarRating = entry.Rating ?? 0;
                hotel.RoomCount = entry.RoomCount ?? 1;
                hotel.Amenities = Clean(entry.Amenities);
                unit = PriceUnit.PerNight;
                break;
            case Restaurant restaurant:
                restaurant.CuisineType = entry.Kind!.Trim();
                restaurant.PriceLevel = entry.PriceLevel;
                restaurant.Rating = entry.Rating;
                restaurant.SupportsReservations = entry.SupportsReservations;
                break;
            case Attraction attraction:
                attraction.OpeningHours = Clean(entry.OpeningHours);
                attraction.BestTimeToVisit = Clean(entry.Season);
                attraction.AdmissionRequired = entry.Price > 0;
                break;
            case Activity activity:
                activity.ActivityType = entry.Kind!.Trim();
                activity.DurationMinutes = entry.DurationMinutes;
                activity.DifficultyLevel = Clean(entry.Difficulty);
                break;
            case Transportation transport:
                transport.Mode = entry.Mode;
                transport.IsPublicTransport = entry.Mode is TransportationMode.Bus or TransportationMode.Train or TransportationMode.Subway;
                transport.IsLocal = entry.IsLocal;
                unit = entry.IsLocal ? PriceUnit.PerDay : PriceUnit.PerTrip;
                break;
        }

        SetPrice(db, item, entry.Price, unit);
    }

    /// <summary>Keeps the item's current price estimate in step with the amount typed in the item form.</summary>
    private static void SetPrice(TripWiseDbContext db, TravelCatalogItem item, decimal? amount, PriceUnit unit)
    {
        var current = CatalogQueries.CurrentEstimate(item.PriceEstimates);
        if (amount is null)
        {
            if (current is not null)
                db.PriceEstimates.Remove(current);
            return;
        }

        if (current is null)
        {
            current = new PriceEstimate { CurrencyCode = "PKR", Unit = unit, EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(5)) };
            item.PriceEstimates.Add(current);
        }

        current.Amount = amount.Value;
        current.Unit = unit;
        current.UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static IQueryable<TravelCatalogItem> ItemSet(TripWiseDbContext db, string module) => module switch
    {
        AdminModules.Hotels => db.Hotels,
        AdminModules.Restaurants => db.Restaurants,
        AdminModules.Attractions => db.Attractions,
        AdminModules.Transportation => db.Transportation,
        AdminModules.Activities => db.Activities,
        _ => throw Missing()
    };

    private static AdminEntry ToEntry(string module, TravelCatalogItem item)
    {
        var entry = new AdminEntry
        {
            Module = module,
            Key = item.Id.ToString(),
            Name = item.Name,
            Description = item.Description,
            Address = item.Address,
            ImageUrl = item.ImageUrl,
            IsActive = item.IsActive,
            DestinationId = item.DestinationId,
            DestinationName = item.Destination.Name,
            CategoryId = item.CategoryId,
            Label = item.Category.Name,
            Latitude = item.Latitude,
            Longitude = item.Longitude,
            Price = CatalogQueries.CurrentPrice(item.PriceEstimates)
        };

        switch (item)
        {
            case Hotel hotel:
                entry.Rating = hotel.StarRating > 0 ? hotel.StarRating : null;
                entry.RoomCount = hotel.RoomCount;
                entry.Amenities = hotel.Amenities;
                break;
            case Restaurant restaurant:
                entry.Kind = entry.Label = restaurant.CuisineType;
                entry.PriceLevel = restaurant.PriceLevel;
                entry.Rating = restaurant.Rating;
                entry.SupportsReservations = restaurant.SupportsReservations;
                break;
            case Attraction attraction:
                entry.OpeningHours = attraction.OpeningHours;
                entry.Season = attraction.BestTimeToVisit;
                break;
            case Activity activity:
                entry.Kind = entry.Label = activity.ActivityType;
                entry.DurationMinutes = activity.DurationMinutes;
                entry.Difficulty = activity.DifficultyLevel;
                break;
            case Transportation transport:
                entry.Mode = transport.Mode;
                entry.IsLocal = transport.IsLocal;
                entry.Label = transport.Mode.ToString();
                break;
        }

        return entry;
    }

    private static AdminEntry ToEntry(PriceEstimate price) => new()
    {
        Module = AdminModules.Pricing,
        Key = price.Id.ToString(),
        Name = price.CatalogItem?.Name ?? $"{price.Category!.Name} estimate",
        IsItemPrice = price.CatalogItemId is not null,
        CategoryId = price.CategoryId,
        Label = price.CatalogItem?.Category.Name ?? price.Category!.Name,
        DestinationId = price.DestinationId,
        DestinationName = price.CatalogItem?.Destination.Name ?? price.Destination?.Name ?? "All destinations",
        Price = price.Amount,
        Unit = price.Unit
    };

    private static async Task<bool> IsAdminAsync(TripWiseDbContext db, Guid userId) =>
        await db.UserRoles.Where(ur => ur.UserId == userId)
            .AnyAsync(ur => db.Roles.Any(r => r.Id == ur.RoleId && r.Name == "Admin"));

    private static async Task<T> FindAsync<T>(DbSet<T> set, string key) where T : class =>
        await set.FindAsync(int.Parse(key)) ?? throw Missing();

    private static async Task<T> FindOrAddAsync<T>(DbSet<T> set, string key, Func<T> create) where T : class
    {
        if (key.Length > 0)
            return await FindAsync(set, key);
        var entity = create();
        set.Add(entity);
        return entity;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static AdminOperationException Missing() => new("This record no longer exists. Refresh the page.");
}
