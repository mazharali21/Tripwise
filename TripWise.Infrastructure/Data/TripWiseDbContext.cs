using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TripWise.Domain;

namespace TripWise.Infrastructure.Data;

public sealed class TripWiseDbContext(
    DbContextOptions<TripWiseDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<TravelCatalogItem> TravelCatalogItems => Set<TravelCatalogItem>();
    public DbSet<Destination> Destinations => Set<Destination>();
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<Attraction> Attractions => Set<Attraction>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Transportation> Transportation => Set<Transportation>();
    public DbSet<LocalService> LocalServices => Set<LocalService>();
    public DbSet<PriceEstimate> PriceEstimates => Set<PriceEstimate>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<TripPreference> TripPreferences => Set<TripPreference>();
    public DbSet<RecommendationRule> RecommendationRules => Set<RecommendationRule>();
    public DbSet<TripRecommendation> TripRecommendations => Set<TripRecommendation>();
    public DbSet<Itinerary> Itineraries => Set<Itinerary>();
    public DbSet<ItineraryItem> ItineraryItems => Set<ItineraryItem>();
    public DbSet<SavedPlace> SavedPlaces => Set<SavedPlace>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureIdentity(modelBuilder);
        ConfigureCatalog(modelBuilder);
        ConfigureLocalServices(modelBuilder);
        ConfigurePrices(modelBuilder);
        ConfigureTrips(modelBuilder);
        ConfigureItinerary(modelBuilder);
        ConfigureSavedPlaces(modelBuilder);
    }

    private static void ConfigureIdentity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("AspNetUsers");
            entity.Property(user => user.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.LastName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
        });

        modelBuilder.Entity<IdentityRole<Guid>>().HasData(
            new IdentityRole<Guid>
            {
                Id = Guid.Parse("a0e3c2b5-31d4-48ef-a34c-d5e8a21197a1"),
                Name = "User",
                NormalizedName = "USER",
                ConcurrencyStamp = "a0e3c2b5-31d4-48ef-a34c-d5e8a21197a1"
            },
            new IdentityRole<Guid>
            {
                Id = Guid.Parse("b1f4d3c6-42e5-49f0-b45d-e6f9b32208b2"),
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "b1f4d3c6-42e5-49f0-b45d-e6f9b32208b2"
            });
    }

    private static void ConfigureCatalog(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(category => category.Id);
            entity.HasIndex(category => category.Name).IsUnique();
            entity.Property(category => category.Name).HasMaxLength(80).IsRequired();
        });

        modelBuilder.Entity<Destination>(entity =>
        {
            entity.ToTable("Destinations");
            entity.HasKey(destination => destination.Id);
            entity.HasIndex(destination => new { destination.CountryCode, destination.Name }).IsUnique();
            entity.Property(destination => destination.Name).HasMaxLength(150).IsRequired();
            entity.Property(destination => destination.CountryCode).HasMaxLength(2).IsRequired();
            entity.Property(destination => destination.Rating).HasPrecision(3, 1);
            entity.Property(destination => destination.EstimatedCost).HasPrecision(18, 2);
            entity.Property(destination => destination.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            entity.HasOne(destination => destination.Category)
                .WithMany(category => category.Destinations)
                .HasForeignKey(destination => destination.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TravelCatalogItem>(entity =>
        {
            entity.ToTable("TravelCatalogItems");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => new { item.DestinationId, item.CategoryId });
            entity.HasIndex(item => item.Name);
            entity.Property(item => item.Name).HasMaxLength(150).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(2000);
            entity.Property(item => item.Address).HasMaxLength(300);
            entity.Property(item => item.ImageUrl).HasMaxLength(500);
            entity.Property(item => item.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

            entity.HasOne(item => item.Destination)
                .WithMany(destination => destination.CatalogItems)
                .HasForeignKey(item => item.DestinationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(item => item.Category)
                .WithMany(category => category.CatalogItems)
                .HasForeignKey(item => item.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Hotel>(entity =>
        {
            entity.ToTable("Hotels", table =>
            {
                table.HasCheckConstraint("CK_Hotels_RoomCount", "`RoomCount` > 0");
                table.HasCheckConstraint("CK_Hotels_StarRating", "`StarRating` >= 0 AND `StarRating` <= 5");
            });
            entity.Property(hotel => hotel.StarRating).HasPrecision(3, 1);
        });

        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.ToTable("Restaurants", table =>
                table.HasCheckConstraint("CK_Restaurants_PriceLevel", "`PriceLevel` BETWEEN 1 AND 4"));
            entity.Property(restaurant => restaurant.Rating).HasPrecision(3, 1);
            entity.Property(restaurant => restaurant.CuisineType).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Attraction>(entity =>
        {
            entity.ToTable("Attractions", table =>
                table.HasCheckConstraint("CK_Attractions_MinimumAge", "`MinimumAge` IS NULL OR `MinimumAge` BETWEEN 0 AND 120"));
            entity.Property(attraction => attraction.OpeningHours).HasMaxLength(1000);
        });

        modelBuilder.Entity<Activity>(entity =>
        {
            entity.ToTable("Activities", table =>
                table.HasCheckConstraint("CK_Activities_DurationMinutes", "`DurationMinutes` IS NULL OR `DurationMinutes` > 0"));
            entity.Property(activity => activity.ActivityType).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Transportation>(entity =>
        {
            entity.ToTable("Transportation", table =>
                table.HasCheckConstraint("CK_Transportation_Capacity", "`Capacity` IS NULL OR `Capacity` > 0"));
            entity.Property(transportation => transportation.Mode).HasConversion<int>();
        });
    }

    private static void ConfigureLocalServices(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LocalService>(entity =>
        {
            entity.ToTable("LocalServices");
            entity.HasKey(service => service.Id);
            entity.HasIndex(service => new { service.DestinationId, service.Type });
            entity.Property(service => service.Type).HasConversion<int>();
            entity.Property(service => service.SignalPercent).HasPrecision(5, 2);
            entity.Property(service => service.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            entity.HasOne(service => service.Destination)
                .WithMany(destination => destination.LocalServices)
                .HasForeignKey(service => service.DestinationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigurePrices(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PriceEstimate>(entity =>
        {
            entity.ToTable("PriceEstimates", table =>
            {
                table.HasCheckConstraint("CK_PriceEstimates_Amount", "`Amount` >= 0");
                table.HasCheckConstraint(
                    "CK_PriceEstimates_ExactlyOneTarget",
                    "(`CatalogItemId` IS NOT NULL AND `CategoryId` IS NULL AND `DestinationId` IS NULL) " +
                    "OR (`CatalogItemId` IS NULL AND `CategoryId` IS NOT NULL)");
                table.HasCheckConstraint(
                    "CK_PriceEstimates_EffectiveDates",
                    "`EffectiveTo` IS NULL OR `EffectiveTo` >= `EffectiveFrom`");
            });
            entity.HasKey(price => price.Id);
            entity.Property(price => price.Amount).HasPrecision(18, 2);
            entity.Property(price => price.CurrencyCode).HasMaxLength(3).IsRequired();
            entity.Property(price => price.Unit).HasConversion<int>();
            entity.Property(price => price.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            entity.Property<int>("DestinationScopeId")
                .HasComputedColumnSql("IFNULL(`DestinationId`, 0)", stored: true);
            entity.HasIndex(price => new
            {
                price.CatalogItemId,
                price.Unit,
                price.CurrencyCode,
                price.EffectiveFrom
            }).IsUnique();
            entity.HasIndex(
                "CategoryId",
                "DestinationScopeId",
                "Unit",
                "CurrencyCode",
                "EffectiveFrom").IsUnique();

            entity.HasOne(price => price.CatalogItem)
                .WithMany(item => item.PriceEstimates)
                .HasForeignKey(price => price.CatalogItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(price => price.Category)
                .WithMany(category => category.PriceEstimates)
                .HasForeignKey(price => price.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(price => price.Destination)
                .WithMany(destination => destination.PriceEstimates)
                .HasForeignKey(price => price.DestinationId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureTrips(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trip>(entity =>
        {
            entity.ToTable("Trips", table =>
            {
                table.HasCheckConstraint("CK_Trips_Budget", "`Budget` > 0");
                table.HasCheckConstraint("CK_Trips_TravelerCount", "`TravelerCount` > 0");
                table.HasCheckConstraint("CK_Trips_DurationDays", "`DurationDays` > 0");
            });
            entity.HasKey(trip => trip.Id);
            entity.HasIndex(trip => new { trip.UserId, trip.StartDate });
            entity.Property(trip => trip.Name).HasMaxLength(150).IsRequired();
            entity.Property(trip => trip.Budget).HasPrecision(18, 2);
            entity.Property(trip => trip.Status).HasConversion<int>();
            entity.Property(trip => trip.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            entity.Property(trip => trip.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

            entity.HasOne(trip => trip.User)
                .WithMany(user => user.Trips)
                .HasForeignKey(trip => trip.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(trip => trip.Destination)
                .WithMany(destination => destination.Trips)
                .HasForeignKey(trip => trip.DestinationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TripPreference>(entity =>
        {
            entity.ToTable("TripPreferences");
            entity.HasKey(preference => preference.Id);
            entity.HasIndex(preference => new { preference.TripId, preference.Type, preference.Value }).IsUnique();
            entity.Property(preference => preference.Type).HasConversion<int>();
            entity.Property(preference => preference.Value).HasMaxLength(150).IsRequired();
            entity.HasOne(preference => preference.Trip)
                .WithMany(trip => trip.Preferences)
                .HasForeignKey(preference => preference.TripId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RecommendationRule>(entity =>
        {
            entity.ToTable("RecommendationRules", table =>
            {
                table.HasCheckConstraint(
                    "CK_RecommendationRules_BudgetPercent",
                    "`MinimumBudgetPercent` >= 0 AND `MinimumBudgetPercent` <= 100 " +
                    "AND (`MaximumBudgetPercent` IS NULL OR (`MaximumBudgetPercent` >= `MinimumBudgetPercent` AND `MaximumBudgetPercent` <= 100))");
                table.HasCheckConstraint("CK_RecommendationRules_Weight", "`Weight` >= 0 AND `Weight` <= 100");
            });
            entity.HasKey(rule => rule.Id);
            entity.HasIndex(rule => new { rule.CategoryId, rule.DestinationId, rule.IsActive });
            entity.Property(rule => rule.Name).HasMaxLength(120).IsRequired();
            entity.Property(rule => rule.Description).HasMaxLength(500);
            entity.Property(rule => rule.MinimumBudgetPercent).HasPrecision(5, 2);
            entity.Property(rule => rule.MaximumBudgetPercent).HasPrecision(5, 2);
            entity.Property(rule => rule.Weight).HasPrecision(5, 2);
            entity.HasOne(rule => rule.Category)
                .WithMany(category => category.RecommendationRules)
                .HasForeignKey(rule => rule.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(rule => rule.Destination)
                .WithMany()
                .HasForeignKey(rule => rule.DestinationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TripRecommendation>(entity =>
        {
            entity.ToTable("TripRecommendations", table =>
            {
                table.HasCheckConstraint("CK_TripRecommendations_Score", "`Score` BETWEEN 0 AND 100");
                table.HasCheckConstraint("CK_TripRecommendations_Rank", "`Rank` > 0");
            });
            entity.HasKey(recommendation => recommendation.Id);
            entity.HasIndex(recommendation => new { recommendation.TripId, recommendation.CatalogItemId }).IsUnique();
            entity.HasIndex(recommendation => new { recommendation.TripId, recommendation.Rank }).IsUnique();
            entity.Property(recommendation => recommendation.Score).HasPrecision(5, 2);
            entity.Property(recommendation => recommendation.Reason).HasMaxLength(500).IsRequired();
            entity.Property(recommendation => recommendation.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            entity.HasOne(recommendation => recommendation.Trip)
                .WithMany(trip => trip.Recommendations)
                .HasForeignKey(recommendation => recommendation.TripId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(recommendation => recommendation.CatalogItem)
                .WithMany(item => item.Recommendations)
                .HasForeignKey(recommendation => recommendation.CatalogItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureItinerary(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Itinerary>(entity =>
        {
            entity.ToTable("Itineraries");
            entity.HasKey(itinerary => itinerary.Id);
            entity.HasIndex(itinerary => itinerary.TripId).IsUnique();
            entity.Property(itinerary => itinerary.Name).HasMaxLength(150).IsRequired();
            entity.Property(itinerary => itinerary.Notes).HasMaxLength(1000);
            entity.Property(itinerary => itinerary.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            entity.Property(itinerary => itinerary.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            entity.HasOne(itinerary => itinerary.Trip)
                .WithOne(trip => trip.Itinerary)
                .HasForeignKey<Itinerary>(itinerary => itinerary.TripId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ItineraryItem>(entity =>
        {
            entity.ToTable("ItineraryItems", table =>
            {
                table.HasCheckConstraint("CK_ItineraryItems_DayNumber", "`DayNumber` > 0");
                table.HasCheckConstraint("CK_ItineraryItems_EstimatedCost", "`EstimatedCost` >= 0");
                table.HasCheckConstraint(
                    "CK_ItineraryItems_TimeRange",
                    "`StartTime` IS NULL OR `EndTime` IS NULL OR `EndTime` > `StartTime`");
            });
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => new { item.ItineraryId, item.DayNumber, item.SortOrder }).IsUnique();
            entity.Property(item => item.Title).HasMaxLength(150).IsRequired();
            entity.Property(item => item.EstimatedCost).HasPrecision(18, 2);
            entity.Property(item => item.Notes).HasMaxLength(500);
            entity.HasOne(item => item.Itinerary)
                .WithMany(itinerary => itinerary.Items)
                .HasForeignKey(item => item.ItineraryId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(item => item.CatalogItem)
                .WithMany(catalogItem => catalogItem.ItineraryItems)
                .HasForeignKey(item => item.CatalogItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureSavedPlaces(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SavedPlace>(entity =>
        {
            entity.ToTable("SavedPlaces", table => table.HasCheckConstraint(
                "CK_SavedPlaces_ExactlyOneTarget",
                "(`CatalogItemId` IS NULL) <> (`DestinationId` IS NULL)"));
            entity.HasKey(savedPlace => savedPlace.Id);
            entity.HasIndex(savedPlace => new { savedPlace.UserId, savedPlace.CatalogItemId }).IsUnique();
            entity.HasIndex(savedPlace => new { savedPlace.UserId, savedPlace.DestinationId }).IsUnique();
            entity.Property(savedPlace => savedPlace.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
            entity.HasOne(savedPlace => savedPlace.User)
                .WithMany(user => user.SavedPlaces)
                .HasForeignKey(savedPlace => savedPlace.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(savedPlace => savedPlace.CatalogItem)
                .WithMany(item => item.SavedPlaces)
                .HasForeignKey(savedPlace => savedPlace.CatalogItemId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(savedPlace => savedPlace.Destination)
                .WithMany()
                .HasForeignKey(savedPlace => savedPlace.DestinationId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
