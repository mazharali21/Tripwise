using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class Attraction : TravelCatalogItem
{
    public bool AdmissionRequired { get; set; }

    [Range(0, 120)]
    public int? MinimumAge { get; set; }

    [MaxLength(1000)]
    public string? OpeningHours { get; set; }

    [MaxLength(80)]
    public string? BestTimeToVisit { get; set; }
}
