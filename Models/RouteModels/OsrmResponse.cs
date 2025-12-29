namespace Cargo_Management.Models.RouteModels;

public class OsrmResponse
{
    public List<Route> routes { get; set; }
}

public class Route
{
    public double distance { get; set; } // meters
    public Geometry geometry { get; set; }
}

public class Geometry
{
    public List<List<double>> coordinates { get; set; }
}
