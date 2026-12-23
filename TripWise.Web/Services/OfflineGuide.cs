using System.Net;
using System.Text;
using TripWise.Domain;
using TripWise.Infrastructure.Services;

namespace TripWise.Web.Services;

/// <summary>Builds the offline guide: one HTML file with the plan, the map and every service, needing no internet to open.</summary>
public sealed class OfflineGuide(AreaMaps maps, IWebHostEnvironment environment)
{
    public static readonly (string Name, string Number)[] Emergency =
        [("Police", "15"), ("Rescue / ambulance", "1122"), ("Edhi ambulance", "115"), ("Motorway police", "130")];

    public static readonly string[] Checklist =
        ["CNIC, passport or other valid ID", "This guide, opened once to check it works", "Weather-appropriate clothing", "Cash for emergencies", "Hotel and transport details", "Phone charged, with a power bank"];

    public string Build(AreaInfo area, Trip? trip)
    {
        var place = area.Destination;
        var pins = maps.Pins(area);
        var codes = pins.ToDictionary(p => p.Source, p => p.Pin.Code, ReferenceEqualityComparer.Instance);
        var map = maps.Render(place.MapKey, pins.Select(p => p.Pin));
        var html = new StringBuilder();

        html.Append("<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1\"><title>")
            .Append(E(place.Name)).Append(" offline guide - TripWise</title><style>").Append(Css).Append(ReadAsset("offline-map.css"))
            .Append("</style></head><body><header><p>TripWise offline guide</p><h1>").Append(E(place.Name)).Append("</h1><p>")
            .Append(E(string.Join(", ", new[] { place.Region, place.BestSeason is null ? null : $"best {place.BestSeason}", place.Altitude }.Where(v => !string.IsNullOrWhiteSpace(v)))))
            .Append("</p></header><main>");

        var sections = new List<(string Id, string Title, string Body)>();
        void Section(string id, string title, string body)
        {
            if (body.Length > 0)
                sections.Add((id, title, body));
        }

        if (trip?.Itinerary is not null)
            Section("plan", "Your plan", Plan(trip));
        if (map is not null)
            Section("map", "Map", $"<p>Drag to move, pinch or use the buttons to zoom. Codes such as M1 match the lists below.</p>{map}");
        Section("emergency", "Emergency numbers", "<ul>" + string.Concat(Emergency.Select(e => $"<li><b>{E(e.Name)}</b> {Phone(e.Number)}</li>")) + "</ul>");
        Section("mobile", "Mobile networks", Networks(area));
        Section("mechanics", "Mechanics and breakdown help", Services(area, codes, LocalServiceType.Mechanic));
        Section("hotels", "Hotels and guest houses",
            Items(area.Items.OfType<Hotel>(), codes, " a night")
            + (area.RoomEstimate is { } room && area.Of(LocalServiceType.GuestHouse).Any() ? $"<p>Prices for these are not listed. A simple double room is usually about PKR {room:N0} a night, so ask first.</p>" : "")
            + Services(area, codes, LocalServiceType.GuestHouse));
        Section("sights", "Places to see and things to do", Items(area.Items.Where(i => i is Attraction or Activity), codes, " per person"));
        Section("food", "Food", Services(area, codes, LocalServiceType.LocalFood)
            + Items(area.Items.OfType<Restaurant>(), codes, " per person") + Services(area, codes, LocalServiceType.Eatery));
        Section("transport", "Getting there and around", Transport(area));
        Section("medical", "Hospitals and pharmacies", Services(area, codes, LocalServiceType.Medical, LocalServiceType.Pharmacy));
        Section("fuel", "Fuel", Services(area, codes, LocalServiceType.FuelStation));
        Section("money", "Banks and police", Services(area, codes, LocalServiceType.Bank, LocalServiceType.Police));
        Section("checklist", "Before you leave", "<ul>" + string.Concat(Checklist.Select(item => $"<li><label><input type=\"checkbox\"> {E(item)}</label></li>")) + "</ul>");

        html.Append("<nav aria-label=\"Contents\">").Append(string.Concat(sections.Select(s => $"<a href=\"#{s.Id}\">{E(s.Title)}</a>"))).Append("</nav>");
        foreach (var section in sections)
            html.Append($"<section id=\"{section.Id}\"><h2>{E(section.Title)}</h2>{section.Body}</section>");

        html.Append("</main><footer><p>Created ").Append(DateTime.UtcNow.AddHours(5).ToString("d MMMM yyyy"))
            .Append(". Prices are estimates. Mapped places come from OpenStreetMap volunteers and can be out of date, so call ahead where a number is given.</p></footer><script>")
            .Append(ReadAsset("js/offline-map.js")).Append("tripWiseMaps();</script></body></html>");
        return html.ToString();
    }

    private static string Plan(Trip trip)
    {
        var html = new StringBuilder($"<p>{trip.StartDate:d MMMM yyyy}, {trip.DurationDays} day(s), {trip.TravelerCount} traveler(s). Budget PKR {trip.Budget:N0}, estimated cost PKR {trip.Itinerary!.Items.Sum(i => i.EstimatedCost):N0}.</p>");
        foreach (var day in trip.Itinerary.Items.GroupBy(i => i.DayNumber).OrderBy(g => g.Key))
        {
            html.Append($"<h3>Day {day.Key}, {trip.StartDate.AddDays(day.Key - 1):ddd d MMM}</h3><table>");
            foreach (var item in day.OrderBy(i => i.SortOrder))
                html.Append($"<tr><td class=\"time\">{item.StartTime:HH:mm}</td><td><b>{E(item.Title)}</b>{(item.Notes is null ? "" : $"<br><small>{E(item.Notes)}</small>")}</td><td class=\"cost\">{(item.EstimatedCost > 0 ? $"PKR {item.EstimatedCost:N0}" : "")}</td></tr>");
            html.Append("</table>");
        }
        return html.ToString();
    }

    private static string Networks(AreaInfo area)
    {
        var networks = area.Of(LocalServiceType.MobileNetwork).ToList();
        if (networks.Count == 0)
            return "<p>We found no published survey for this area. Carry SIMs from two networks and tell someone your route.</p>";
        return "<ol>" + string.Concat(networks.Select(n => $"<li><b>{E(n.Name)}</b>{(n.SignalPercent is { } signal ? $" {signal:0.#}% 4G signal" : "")}</li>"))
            + $"</ol><p><small>{E(networks[0].Description)} {E(networks[0].Source)}. Signal drops in valleys and on trails.</small></p>";
    }

    private static string Items(IEnumerable<TravelCatalogItem> items, Dictionary<object, string> codes, string unit)
    {
        var rows = string.Concat(items.Select(item =>
        {
            var price = AreaInfo.PriceOf(item);
            return $"<li>{Code(codes, item)}<b>{E(item.Name)}</b>{(price is null ? "" : price == 0 ? ", free" : $", PKR {price:N0}{unit}")}<br><small>{E(item.Description)}{(item.Address is null ? "" : $" {E(item.Address)}.")}</small></li>";
        }));
        return rows.Length == 0 ? "" : $"<ul class=\"places\">{rows}</ul>";
    }

    private static string Transport(AreaInfo area)
    {
        var rows = string.Concat(area.Items.OfType<Transportation>().Select(t =>
        {
            var estimate = t.PriceEstimates.Any(p => p.Unit == PriceUnit.PerDay) ? " a day" : " a trip";
            return $"<li><b>{E(t.Name)}</b>{(AreaInfo.PriceOf(t) is { } price ? $", PKR {price:N0}{estimate}" : "")}<br><small>{E(t.Description)}</small></li>";
        }));
        return rows.Length == 0 ? "" : $"<ul class=\"places\">{rows}</ul>";
    }

    private static string Services(AreaInfo area, Dictionary<object, string> codes, params LocalServiceType[] types)
    {
        var rows = string.Concat(area.Services.Where(s => types.Contains(s.Type)).Select(s =>
            $"<li>{Code(codes, s)}<b>{E(s.Name)}</b>{(s.Phone is null ? "" : " " + Phone(s.Phone))}{(s.Description is null && s.Address is null ? "" : $"<br><small>{E(string.Join(". ", new[] { s.Description?.TrimEnd('.'), s.Address }.Where(v => !string.IsNullOrWhiteSpace(v))))}</small>")}{(s.Latitude is null || codes.ContainsKey(s) ? "" : $"<br><small>Not on this map. <a href=\"{E(AreaMaps.DirectionsUrl(s))}\">Directions</a> (needs internet)</small>")}</li>"));
        return rows.Length == 0 ? "" : $"<ul class=\"places\">{rows}</ul>";
    }

    private static string Code(Dictionary<object, string> codes, object source) =>
        codes.TryGetValue(source, out var code) ? $"<span class=\"code\">{code}</span>" : "";

    private static string Phone(string number) =>
        $"<a href=\"tel:{E(string.Concat(number.Where(c => char.IsAsciiDigit(c) || c == '+')))}\">{E(number)}</a>";

    private string ReadAsset(string path)
    {
        using var reader = new StreamReader(environment.WebRootFileProvider.GetFileInfo(path).CreateReadStream());
        return reader.ReadToEnd();
    }

    private static string E(string? value) => WebUtility.HtmlEncode(value ?? "");

    private const string Css = """
        *{box-sizing:border-box}body{margin:0;font:16px/1.5 'DM Sans','Segoe UI',system-ui,sans-serif;color:#0f1b2d;background:#f5f8fb}
        header{padding:1.5rem 1rem;background:#0f1b2d;color:#fff}header h1{margin:.1rem 0;font-size:2rem;line-height:1.15}header p{margin:0;opacity:.85}
        header>*,main,footer{max-width:820px;margin-left:auto;margin-right:auto}main{padding:1rem}
        nav{display:flex;flex-wrap:wrap;gap:.5rem;margin-bottom:1rem}nav a{padding:.45rem .8rem;border-radius:99px;background:#fff;border:1px solid #cfd6df;text-decoration:none;font-size:.88rem}
        a{color:#1858b3}section{margin-bottom:1rem;padding:1.1rem;background:#fff;border:1px solid #e4e9f0;border-radius:14px}
        h2{margin:0 0 .6rem;font-size:1.25rem}h3{margin:1.1rem 0 .3rem;font-size:1rem}small{color:#5b6675}ul,ol{margin:.3rem 0;padding-left:1.2rem}
        .places{padding:0;list-style:none}.places li{padding:.6rem 0;border-top:1px solid #eef1f5}.places li:first-child{border:0}
        .code{display:inline-block;min-width:2.1rem;margin-right:.5rem;padding:0 .35rem;border-radius:6px;background:#0f1b2d;color:#fff;font-size:.78rem;font-weight:700;text-align:center}
        table{width:100%;border-collapse:collapse}td{padding:.5rem .4rem;vertical-align:top;border-top:1px solid #eef1f5}.time{width:3.6rem;color:#5b6675}.cost{text-align:right;white-space:nowrap}
        footer{padding:0 1rem 2rem;color:#5b6675;font-size:.85rem}
        @media print{nav,.tw-map-zoom,.tw-map-layers{display:none}section{break-inside:avoid}}

        """;
}
