using System.ComponentModel.DataAnnotations.Schema;

namespace Cargo_Management.Models;

public class Route
{
    public int Id { get; set; }
    public int vehicleId { get; set; }
    public List<RouteStation> routeStations { get; set; } = [];
    public List<RouteCargo> routeCargos { get; set; } = [];
    
    [NotMapped]
    public List<Station> stations { get; set; }
    [NotMapped]
    public List<Cargo> cargos { get; set; }
}