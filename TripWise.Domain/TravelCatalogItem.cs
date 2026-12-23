using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public abstract class TravelCatalogItem
{
    public int Id { get; set; }

    public int DestinationId { get; set; }

    public int CategoryId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [Range(-90, 90)]
    public double? Latitude { get; set; }

    [Range(-180, 180)]
    public double? Longitude { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; }

    public Destination Destination { get; set; } = null!;

    public Category Category { get; set; } = null!;

    public ICollection<PriceEstimate> PriceEstimates { get; set; } = new List<PriceEstimate>();

    public ICollection<TripRecommendation> Recommendations { get; set; } = new List<TripRecommendation>();

    public ICollection<ItineraryItem> ItineraryItems { get; set; } = new List<ItineraryItem>();

    public ICollection<SavedPlace> SavedPlaces { get; set; } = new List<SavedPlace>();
}
