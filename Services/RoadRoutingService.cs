using System.Text.Json;
using Cargo_Management.Models;
using Cargo_Management.Models.RouteModels;
using Newtonsoft.Json;

namespace Cargo_Management.Services;

public class RoadRoutingService
{
    private readonly HttpClient _http;

    public RoadRoutingService(HttpClient http)
    {
        _http = http;
    }

    public async Task<RouteResult> GetRouteAsync(
        double startLat, double startLon,
        double endLat, double endLon)
    {
        string url =
            $"https://router.project-osrm.org/route/v1/driving/" +
            $"{startLon},{startLat};{endLon},{endLat}" +
            "?overview=full&geometries=geojson";

        var json = await _http.GetStringAsync(url);
        var data = JsonConvert.DeserializeObject<OsrmResponse>(json);

        var route = data.routes[0];

        var result = new RouteResult
        {
            DistanceKm = route.distance / 1000.0
        };

        foreach (var c in route.geometry.coordinates)
        {
            result.Path.Add(new Location
            {
                Longitude = c[0],
                Latitude = c[1]
            });
        }

        return result;
    }
    
    public async Task<double> GetRoadDistanceKmAsync(
        double startLat, double startLon,
        double endLat, double endLon)
    {
        // OSRM expects: lon,lat
        string url =
            $"https://router.project-osrm.org/route/v1/driving/" +
            $"{startLon},{startLat};{endLon},{endLat}?overview=false";

        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(json);

        // distance is in METERS
        double distanceMeters = doc
            .RootElement
            .GetProperty("routes")[0]
            .GetProperty("distance")
            .GetDouble();

        return Math.Round(distanceMeters / 1000, 2); // km
    }
}
