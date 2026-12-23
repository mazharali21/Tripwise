using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class Transportation : TravelCatalogItem
{
    public TransportationMode Mode { get; set; }

    public bool IsPublicTransport { get; set; }

    /// <summary>True for getting around at the destination, false for travelling to it.</summary>
    public bool IsLocal { get; set; }

    [Range(1, 1000)]
    public int? Capacity { get; set; }
}
