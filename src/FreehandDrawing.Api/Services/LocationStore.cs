using System.Text.Json;
using FreehandDrawing.Api.Models;

namespace FreehandDrawing.Api.Services;

public sealed class LocationStore(IReadOnlyList<Location> locations)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public IReadOnlyList<Location> All => locations;

    // With a real database this is the query: plain comparisons an index can serve, run before any shape maths.
    public IEnumerable<Location> InSquare(SearchBounds square) =>
        locations.Where(c => c.Latitude >= square.MinLat && c.Latitude <= square.MaxLat &&
                             c.Longitude >= square.MinLng && c.Longitude <= square.MaxLng);

    public static LocationStore Load(string path)
    {
        using var stream = File.OpenRead(path);
        var items = JsonSerializer.Deserialize<List<Location>>(stream, Json)
                    ?? throw new InvalidDataException($"{path} is empty.");
        return new LocationStore(items);
    }
}
