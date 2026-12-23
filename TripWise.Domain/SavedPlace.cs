namespace TripWise.Domain;

public sealed class SavedPlace
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    /// <summary>Exactly one of CatalogItemId and DestinationId is set.</summary>
    public int? CatalogItemId { get; set; }

    public int? DestinationId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public TravelCatalogItem? CatalogItem { get; set; }

    public Destination? Destination { get; set; }
}
