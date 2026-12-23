using System.ComponentModel.DataAnnotations;

namespace TripWise.Domain;

public sealed class TripPreference
{
    public int Id { get; set; }

    public int TripId { get; set; }

    public PreferenceType Type { get; set; }

    [Required, MaxLength(150)]
    public string Value { get; set; } = string.Empty;

    public Trip Trip { get; set; } = null!;
}
