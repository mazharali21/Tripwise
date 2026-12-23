using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class TripRecommendation
{
    public int Id { get; set; }

    public int TripId { get; set; }

    public int CatalogItemId { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal Score { get; set; }

    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Rank { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public Trip Trip { get; set; } = null!;

    public TravelCatalogItem CatalogItem { get; set; } = null!;
}
