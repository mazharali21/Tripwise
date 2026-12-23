using System.Text;
using Microsoft.AspNetCore.Mvc;
using TripWise.Infrastructure.Services;
using TripWise.Web.Services;

namespace TripWise.Web.Controllers;

public sealed class GuideController(TripPlanner planner, TripService trips, OfflineGuide guide) : Controller
{
    /// <summary>Downloads the offline guide. A trip id adds that trip's day plan and works only for its owner.</summary>
    [HttpGet("/guide/{destinationId:int}")]
    public async Task<IActionResult> Download(int destinationId, int? trip)
    {
        var plan = trip is { } tripId && User.UserId() is { } userId ? await trips.GetTripAsync(userId, tripId) : null;
        if (trip is not null && plan?.DestinationId != destinationId)
            return NotFound();
        if (await planner.GetAreaAsync(destinationId) is not { } area)
            return NotFound();

        var name = string.Join('-', area.Destination.Name.ToLowerInvariant()
            .Split([' ', '&', '\'', '/', '"'], StringSplitOptions.RemoveEmptyEntries));
        return File(Encoding.UTF8.GetBytes(guide.Build(area, plan)), "text/html; charset=utf-8", $"tripwise-{name}-offline-guide.html");
    }
}
