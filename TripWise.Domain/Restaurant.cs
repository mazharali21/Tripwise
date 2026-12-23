using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class Restaurant : TravelCatalogItem
{
    [Required, MaxLength(100)]
    public string CuisineType { get; set; } = string.Empty;

    [Range(1, 4)]
    public int PriceLevel { get; set; }

    [Range(0, 5)]
    public decimal? Rating { get; set; }

    public bool SupportsReservations { get; set; }
}
