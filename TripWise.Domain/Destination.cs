using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class Destination
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(2), RegularExpression("^[A-Z]{2}$")]
    public string CountryCode { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Region { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public int? CategoryId { get; set; }

    [Range(0, 5)]
    public decimal? Rating { get; set; }

    [MaxLength(80)]
    public string? BestSeason { get; set; }

    [MaxLength(50)]
    public string? IdealDuration { get; set; }

    [MaxLength(50)]
    public string? Altitude { get; set; }

    /// <summary>Estimated trip cost per person in PKR.</summary>
    [Range(typeof(decimal), "0", "999999999.99")]
    public decimal EstimatedCost { get; set; }

    [Range(-90, 90)]
    public double? Latitude { get; set; }

    [Range(-180, 180)]
    public double? Longitude { get; set; }

    /// <summary>File name (without extension) of the offline map in wwwroot/maps.</summary>
    [MaxLength(50)]
    public string? MapKey { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; }

    public Category? Category { get; set; }

    public ICollection<TravelCatalogItem> CatalogItems { get; set; } = new List<TravelCatalogItem>();

    public ICollection<LocalService> LocalServices { get; set; } = new List<LocalService>();

    public ICollection<Trip> Trips { get; set; } = new List<Trip>();

    public ICollection<PriceEstimate> PriceEstimates { get; set; } = new List<PriceEstimate>();
}
