using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class Hotel : TravelCatalogItem
{
    [Range(0, 5)]
    public decimal StarRating { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomCount { get; set; }

    [MaxLength(1000)]
    public string? Amenities { get; set; }
}
