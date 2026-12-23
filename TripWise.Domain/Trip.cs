using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class Trip
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public int DestinationId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999.99")]
    public decimal Budget { get; set; }

    [Range(1, 100)]
    public int TravelerCount { get; set; }

    [Range(1, 365)]
    public int DurationDays { get; set; }

    public DateOnly StartDate { get; set; }

    public TripStatus Status { get; set; } = TripStatus.Draft;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public Destination Destination { get; set; } = null!;

    public ICollection<TripPreference> Preferences { get; set; } = new List<TripPreference>();

    public ICollection<TripRecommendation> Recommendations { get; set; } = new List<TripRecommendation>();

    public Itinerary? Itinerary { get; set; }
}
