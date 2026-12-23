using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using TripWise.Domain;
using TripWise.Infrastructure.Services;

namespace TripWise.Web.Services;

/// <summary>A place drawn on the map. The code is also printed next to the place in lists, so both can be matched.</summary>
public sealed record MapPin(string Code, string Layer, string Name, string? Detail, string? Phone, double Lat, double Lon);

/// <summary>
/// Draws area maps as SVG from road and water outlines stored in wwwroot/maps (OpenStreetMap data, ODbL).
/// They contain no online tiles, so the same drawing works inside the offline guide.
/// </summary>
public sealed class AreaMaps(IWebHostEnvironment environment)
{
    private sealed record MapFile(
        string Key, string Name, double North, double West, double Kx, double Ky, double Km,
        string Water, string Green, string Sand, string Coast, string River, string Stream, string Rail,
        string Major, string Mid, string Minor, string Trail, JsonElement[][] Places, JsonElement[][] Peaks);

    /// <summary>Layers in drawing order: id, label, code letter and color.</summary>
    public static readonly (string Id, string Label, string Letter, string Color)[] Layers =
    [
        ("sights", "Sights and activities", "", "#1f6fdb"),
        ("stay", "Places to stay", "H", "#7a3fb8"),
        ("food", "Places to eat", "E", "#b85a00"),
        ("mechanic", "Mechanics", "M", "#1f2d3d"),
        ("fuel", "Fuel", "F", "#0b7a75"),
        ("medical", "Hospitals and pharmacies", "D", "#c62828"),
        ("other", "Banks and police", "B", "#4a6b1f")
    ];

    private readonly ConcurrentDictionary<string, MapFile?> files = new();

    /// <summary>Numbers every place that is on the area's map, in the same order on the map, the page and the guide.</summary>
    public List<(MapPin Pin, object Source)> Pins(AreaInfo area)
    {
        var map = Load(area.Destination.MapKey);
        var pins = new List<(MapPin, object)>();
        var counters = new Dictionary<string, int>();

        void Add(string layer, object source, string name, string? detail, string? phone, double? lat, double? lon)
        {
            if (map is null || lat is null || lon is null || Project(map, lat.Value, lon.Value) is null)
                return;
            var number = counters[layer] = counters.GetValueOrDefault(layer) + 1;
            var letter = Layers.First(l => l.Id == layer).Letter;
            pins.Add((new MapPin(letter + number, layer, name, detail, phone, lat.Value, lon.Value), source));
        }

        foreach (var item in area.Items.OrderBy(i => i is not Attraction).ThenBy(i => i.Name))
        {
            var layer = item switch { Hotel => "stay", Restaurant => "food", Attraction or Activity => "sights", _ => null };
            if (layer is not null)
                Add(layer, item, item.Name, item.Category.Name, null, item.Latitude, item.Longitude);
        }

        foreach (var service in area.Services)
        {
            if (LayerOf(service.Type) is { } layer)
                Add(layer, service, service.Name, service.Description, service.Phone, service.Latitude, service.Longitude);
        }

        return pins;
    }

    private static string? LayerOf(LocalServiceType type) => type switch
    {
        LocalServiceType.Mechanic => "mechanic",
        LocalServiceType.FuelStation => "fuel",
        LocalServiceType.Medical or LocalServiceType.Pharmacy => "medical",
        LocalServiceType.Bank or LocalServiceType.Police => "other",
        LocalServiceType.GuestHouse => "stay",
        LocalServiceType.Eatery => "food",
        _ => null
    };

    /// <summary>The interactive map markup, or null when the destination has no map. Behavior is in js/offline-map.js.</summary>
    public string? Render(string? key, IEnumerable<MapPin> pins)
    {
        if (Load(key) is not { } map)
            return null;

        var inside = pins.Select(pin => (Pin: pin, At: Project(map, pin.Lat, pin.Lon)))
            .Where(p => p.At is not null).Select(p => (p.Pin, p.At!.Value.X, p.At.Value.Y)).ToList();
        var html = new StringBuilder();
        html.Append($"<div class=\"tw-map\" data-km=\"{N(map.Km * 2)}\"><div class=\"tw-map-layers\" role=\"group\" aria-label=\"Places shown on the map\">");
        foreach (var layer in Layers.Where(l => inside.Any(p => p.Pin.Layer == l.Id)))
            html.Append($"<label><input type=\"checkbox\" value=\"{layer.Id}\"{(layer.Id is "sights" or "mechanic" or "stay" ? " checked" : "")}><i style=\"background:{layer.Color}\"></i>{layer.Label}</label>");
        html.Append("</div><div class=\"tw-map-frame\">")
            .Append($"<svg viewBox=\"0 0 1000 1000\" preserveAspectRatio=\"xMidYMid slice\" role=\"img\" aria-label=\"Map of {E(map.Name)}\"><rect width=\"1000\" height=\"1000\" fill=\"#f4f3ee\"/><g class=\"tw-map-world\"><g transform=\"scale(.1)\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\">");

        void Path(string data, string style)
        {
            if (data.Length > 0)
                html.Append($"<path vector-effect=\"non-scaling-stroke\" d=\"{data}\" style=\"{style}\"/>");
        }

        Path(map.Green, "fill:#dcebd0");
        Path(map.Sand, "fill:#f3e6bd");
        Path(map.Water, "fill:#a9d3ec");
        Path(map.Coast, "stroke:#5fa8cf;stroke-width:2.5px");
        Path(map.Stream, "stroke:#c3dfef;stroke-width:1px");
        Path(map.River, "stroke:#8fc4e3;stroke-width:3px");
        Path(map.Trail, "stroke:#a08a6a;stroke-width:1px;stroke-dasharray:4 3");
        Path(map.Minor, "stroke:#cfcbc0;stroke-width:1.2px");
        Path(map.Rail, "stroke:#777;stroke-width:1.5px;stroke-dasharray:6 3");
        Path(map.Mid, "stroke:#c9b27a;stroke-width:3px");
        Path(map.Mid, "stroke:#fff6d8;stroke-width:1.8px");
        Path(map.Major, "stroke:#c98524;stroke-width:4.6px");
        Path(map.Major, "stroke:#ffd27a;stroke-width:3px");
        html.Append("</g>");

        void Label(double x, double y, string css, string content) =>
            html.Append($"<g class=\"tw-fixed {css}\" data-x=\"{N(x)}\" data-y=\"{N(y)}\" transform=\"translate({N(x)} {N(y)})\">{content}</g>");

        foreach (var peak in map.Peaks)
            Label(peak[0].GetDouble(), peak[1].GetDouble(), "tw-map-peak", $"<path d=\"M-5 4L0-5 5 4z\"/><text x=\"8\" y=\"4\">{E(peak[2].GetString())}</text>");
        foreach (var place in map.Places)
            Label(place[0].GetDouble(), place[1].GetDouble(), place[3].GetInt32() == 1 ? "tw-map-town" : "tw-map-place", $"<text text-anchor=\"middle\">{E(place[2].GetString())}</text>");
        foreach (var (pin, x, y) in inside.OrderByDescending(p => p.Pin.Layer != "sights").ThenByDescending(p => p.Y))
        {
            var color = Layers.First(l => l.Id == pin.Layer).Color;
            html.Append($"<g class=\"tw-fixed tw-pin\" data-layer=\"{pin.Layer}\" data-x=\"{N(x)}\" data-y=\"{N(y)}\" data-name=\"{E($"{pin.Code}  {pin.Name}")}\" data-detail=\"{E(pin.Detail)}\" data-phone=\"{E(pin.Phone)}\" tabindex=\"0\" role=\"button\" aria-label=\"{E($"{pin.Code} {pin.Name}")}\" transform=\"translate({N(x)} {N(y)})\"><circle r=\"11\" fill=\"{color}\" stroke=\"#fff\" stroke-width=\"2\"/><text text-anchor=\"middle\" y=\"3.6\">{E(pin.Code)}</text></g>");
        }

        html.Append("</g></svg><div class=\"tw-map-zoom\"><button type=\"button\" data-zoom=\"1.6\" aria-label=\"Zoom in\">+</button><button type=\"button\" data-zoom=\"0.625\" aria-label=\"Zoom out\">&minus;</button></div>")
            .Append("<div class=\"tw-map-scale\"><span></span></div><div class=\"tw-map-info\" role=\"status\" hidden></div></div>")
            .Append("<p class=\"tw-map-credit\">Map data &copy; OpenStreetMap contributors, available under the Open Database License (openstreetmap.org/copyright).</p></div>");
        return html.ToString();
    }

    /// <summary>Position on the 1000 x 1000 drawing, or null when the place is outside it.</summary>
    private static (double X, double Y)? Project(MapFile map, double lat, double lon)
    {
        var (x, y) = ((lon - map.West) * map.Kx, (map.North - lat) * map.Ky);
        return x is > 0 and < 1000 && y is > 0 and < 1000 ? (x, y) : null;
    }

    /// <summary>Directions link for places that are too far away for the area map.</summary>
    public static string DirectionsUrl(LocalService service) =>
        string.Create(CultureInfo.InvariantCulture, $"https://www.google.com/maps/search/?api=1&query={service.Latitude},{service.Longitude}");

    private MapFile? Load(string? key)
    {
        if (string.IsNullOrEmpty(key) || !key.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-'))
            return null;
        return files.GetOrAdd(key, name =>
        {
            var file = environment.WebRootFileProvider.GetFileInfo($"maps/{name}.json");
            if (!file.Exists)
                return null;
            using var stream = file.CreateReadStream();
            return JsonSerializer.Deserialize<MapFile>(stream, JsonSerializerOptions.Web);
        });
    }

    private static string N(double value) => value.ToString("0.#", CultureInfo.InvariantCulture);
    private static string E(string? value) => WebUtility.HtmlEncode(value ?? "");
}
