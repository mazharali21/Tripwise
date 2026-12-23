using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class RecommendationRule
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public int? DestinationId { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal MinimumBudgetPercent { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal? MaximumBudgetPercent { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal Weight { get; set; } = 1;

    public int Priority { get; set; }

    public bool IsActive { get; set; } = true;

    public Category Category { get; set; } = null!;

    public Destination? Destination { get; set; }
}
