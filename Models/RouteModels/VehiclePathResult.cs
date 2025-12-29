namespace Cargo_Management.Models.RouteModels;

public class VehiclePathResult
{
    public Vehicle? vehicle { get; set; }
    public List<Station> stations { get; set; } = [];
    
    public int totalWeight { get; set; }
    
    public int routeId { get; set; }
}