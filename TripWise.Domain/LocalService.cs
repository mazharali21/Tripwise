using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

/// <summary>Practical help at a destination: mobile networks, mechanics, fuel, medical care, places without a known price and foods to try.</summary>
public sealed class LocalService
{
    public int Id { get; set; }

    public int DestinationId { get; set; }

    public LocalServiceType Type { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(50)]
    public string? Phone { get; set; }

    [MaxLength(200)]
    public string? Address { get; set; }

    [Range(-90, 90)]
    public double? Latitude { get; set; }

    [Range(-180, 180)]
    public double? Longitude { get; set; }

    /// <summary>Best first within its type; null when the entries are not ranked.</summary>
    [Range(1, 100)]
    public int? Rank { get; set; }

    /// <summary>Surveyed 4G signal confidence for mobile networks.</summary>
    [Range(0, 100)]
    public decimal? SignalPercent { get; set; }

    [MaxLength(200)]
    public string? Source { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; }

    public Destination Destination { get; set; } = null!;
}
