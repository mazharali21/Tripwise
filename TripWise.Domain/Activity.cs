using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class Activity : TravelCatalogItem
{
    [Required, MaxLength(100)]
    public string ActivityType { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int? DurationMinutes { get; set; }

    [MaxLength(50)]
    public string? DifficultyLevel { get; set; }
}
