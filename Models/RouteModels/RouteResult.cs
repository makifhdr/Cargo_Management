namespace Cargo_Management.Models.RouteModels;

public class RouteResult
{
    public double DistanceKm { get; set; }
    public List<Location> Path { get; set; } = new();
}