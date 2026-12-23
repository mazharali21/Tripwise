using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class Category
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Destination> Destinations { get; set; } = new List<Destination>();

    public ICollection<TravelCatalogItem> CatalogItems { get; set; } = new List<TravelCatalogItem>();

    public ICollection<PriceEstimate> PriceEstimates { get; set; } = new List<PriceEstimate>();

    public ICollection<RecommendationRule> RecommendationRules { get; set; } = new List<RecommendationRule>();
}
