using System.ComponentModel.DataAnnotations;
using TripWise.Domain;

namespace TripWise.Infrastructure.Services;

public static class AdminModules
{
    public const string Users = "users";
    public const string Destinations = "destinations";
    public const string Hotels = "hotels";
    public const string Restaurants = "restaurants";
    public const string Attractions = "attractions";
    public const string Transportation = "transportation";
    public const string Activities = "activities";
    public const string LocalServices = "services";
    public const string Pricing = "pricing";
    public const string Categories = "categories";
    public const string Recommendations = "recommendations";

    public static bool IsCatalogItem(string module) =>
        module is Hotels or Restaurants or Attractions or Transportation or Activities;
}

/// <summary>One admin table row / form. Which fields apply depends on <see cref="Module"/>.</summary>
public sealed class AdminEntry : IValidatableObject
{
    public string Module { get; init; } = "";

    /// <summary>Database id, or empty for a record that has not been saved yet.</summary>
    public string Key { get; init; } = "";

    public string Name { get; set; } = "";

    [StringLength(2000, ErrorMessage = "Description can be at most 2000 characters.")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
    public int? DestinationId { get; set; }
    public string DestinationName { get; set; } = "";
    public int? CategoryId { get; set; }

    /// <summary>Display text for the category column.</summary>
    public string Label { get; set; } = "";

    [StringLength(100, ErrorMessage = "Province / region can be at most 100 characters.")]
    public string? Region { get; set; }

    [StringLength(300, ErrorMessage = "Address can be at most 300 characters.")]
    public string? Address { get; set; }

    [StringLength(500, ErrorMessage = "Image URL can be at most 500 characters.")]
    public string? ImageUrl { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Enter an amount of zero or more.")]
    public decimal? Price { get; set; }

    [Range(typeof(decimal), "0", "5", ErrorMessage = "Rating must be between 0 and 5.")]
    public decimal? Rating { get; set; }

    [StringLength(80, ErrorMessage = "Season can be at most 80 characters.")]
    public string? Season { get; set; }

    [StringLength(50, ErrorMessage = "Duration can be at most 50 characters.")]
    public string? Duration { get; set; }

    [StringLength(50, ErrorMessage = "Altitude can be at most 50 characters.")]
    public string? Altitude { get; set; }

    [StringLength(1000, ErrorMessage = "Opening hours can be at most 1000 characters.")]
    public string? OpeningHours { get; set; }

    [StringLength(1000, ErrorMessage = "Facilities can be at most 1000 characters.")]
    public string? Amenities { get; set; }

    [Range(1, 10000, ErrorMessage = "Rooms must be between 1 and 10,000.")]
    public int? RoomCount { get; set; }

    /// <summary>Cuisine for restaurants, activity type for activities.</summary>
    [StringLength(100, ErrorMessage = "Type can be at most 100 characters.")]
    public string? Kind { get; set; }

    [Range(1, 4, ErrorMessage = "Choose a price level.")]
    public int PriceLevel { get; set; } = 2;

    public bool SupportsReservations { get; set; }

    [Range(1, 1440, ErrorMessage = "Duration must be between 1 and 1440 minutes.")]
    public int? DurationMinutes { get; set; }

    [StringLength(50, ErrorMessage = "Difficulty can be at most 50 characters.")]
    public string? Difficulty { get; set; }

    public LocalServiceType ServiceType { get; set; } = LocalServiceType.Mechanic;

    [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90.")]
    public double? Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180.")]
    public double? Longitude { get; set; }

    [Range(1, 100, ErrorMessage = "Rank must be between 1 and 100.")]
    public int? Rank { get; set; }

    [Range(typeof(decimal), "0", "100", ErrorMessage = "Signal must be between 0 and 100.")]
    public decimal? SignalPercent { get; set; }

    [StringLength(200, ErrorMessage = "Source can be at most 200 characters.")]
    public string? Source { get; set; }

    /// <summary>Transport used at the destination, priced per day, rather than for reaching it.</summary>
    public bool IsLocal { get; set; }

    public TransportationMode Mode { get; set; } = TransportationMode.Bus;
    public PriceUnit Unit { get; set; } = PriceUnit.PerPerson;

    /// <summary>True for a price that belongs to a specific hotel, restaurant etc. rather than to a category.</summary>
    public bool IsItemPrice { get; set; }

    [Range(typeof(decimal), "0", "100", ErrorMessage = "Budget share must be between 0 and 100.")]
    public decimal MinPercent { get; set; }

    [Range(typeof(decimal), "0", "100", ErrorMessage = "Budget share must be between 0 and 100.")]
    public decimal? MaxPercent { get; set; }

    public string Email { get; set; } = "";

    [StringLength(32, ErrorMessage = "Phone number can be at most 32 characters.")]
    public string? Phone { get; set; }

    public AdminEntry Copy() => (AdminEntry)MemberwiseClone();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Checked here rather than with [Required] so that every missing field is reported together.
        if (Name.Trim().Length is < 2 or > 120)
            yield return Error("Enter a name of 2 to 120 characters.", nameof(Name));

        if ((AdminModules.IsCatalogItem(Module) || Module == AdminModules.LocalServices) && DestinationId is null)
            yield return Error("Choose a destination.", nameof(DestinationId));

        if (Module is AdminModules.Destinations or AdminModules.Attractions or AdminModules.Recommendations
            && CategoryId is null)
            yield return Error("Choose a category.", nameof(CategoryId));

        if (Module == AdminModules.Pricing && !IsItemPrice && CategoryId is null)
            yield return Error("Choose an expense category.", nameof(CategoryId));

        if (Module == AdminModules.Pricing && Price is null)
            yield return Error("Enter an amount.", nameof(Price));

        if (Module == AdminModules.Destinations && string.IsNullOrWhiteSpace(Region))
            yield return Error("Province / region is required.", nameof(Region));

        if (Module is AdminModules.Restaurants or AdminModules.Activities && string.IsNullOrWhiteSpace(Kind))
            yield return Error(Module == AdminModules.Restaurants ? "Cuisine is required." : "Activity type is required.", nameof(Kind));

        if (Latitude is null != Longitude is null)
            yield return Error("Enter both latitude and longitude, or leave both empty.", nameof(Longitude));

        if (Module == AdminModules.LocalServices && Address?.Length > 200)
            yield return Error("Address can be at most 200 characters.", nameof(Address));

        if (Module is AdminModules.Categories or AdminModules.Recommendations or AdminModules.LocalServices && Description?.Length > 500)
            yield return Error("Description can be at most 500 characters.", nameof(Description));

        if (Module == AdminModules.Categories && Name.Length > 80)
            yield return Error("Category names can be at most 80 characters.", nameof(Name));

        if (MaxPercent < MinPercent)
            yield return Error("Maximum share must not be below the minimum share.", nameof(MaxPercent));

        if (!string.IsNullOrWhiteSpace(ImageUrl) && !IsImageUrl(ImageUrl))
            yield return Error("Enter a full http(s) image address, or a site path such as /images/places/hunza.jpg.", nameof(ImageUrl));
    }

    private static bool IsImageUrl(string value) =>
        (value.StartsWith('/') && !value.StartsWith("//"))
        || (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme is ("http" or "https"));

    private static ValidationResult Error(string message, string member) => new(message, [member]);
}
