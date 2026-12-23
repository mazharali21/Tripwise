using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class Itinerary
{
    public int Id { get; set; }

    public int TripId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Trip Trip { get; set; } = null!;

    public ICollection<ItineraryItem> Items { get; set; } = new List<ItineraryItem>();
}
