using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class PriceEstimate
{
    public int Id { get; set; }

    public int? CatalogItemId { get; set; }

    public int? CategoryId { get; set; }

    public int? DestinationId { get; set; }

    [Range(typeof(decimal), "0", "999999999.99")]
    public decimal Amount { get; set; }

    [Required, StringLength(3, MinimumLength = 3)]
    public string CurrencyCode { get; set; } = "USD";

    public PriceUnit Unit { get; set; }

    public DateOnly EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public TravelCatalogItem? CatalogItem { get; set; }

    public Category? Category { get; set; }

    public Destination? Destination { get; set; }
}
