using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class ItineraryItem
{
    public int Id { get; set; }

    public int ItineraryId { get; set; }

    public int? CatalogItemId { get; set; }

    public int DayNumber { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    [Range(typeof(decimal), "0", "999999999.99")]
    public decimal EstimatedCost { get; set; }

    public int SortOrder { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public Itinerary Itinerary { get; set; } = null!;

    public TravelCatalogItem? CatalogItem { get; set; }
}
