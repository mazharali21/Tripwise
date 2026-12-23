using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TripWise.Domain;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<Trip> Trips { get; set; } = new List<Trip>();

    public ICollection<SavedPlace> SavedPlaces { get; set; } = new List<SavedPlace>();
}
