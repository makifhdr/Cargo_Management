using Cargo_Management.Controllers.Attributes;
using Cargo_Management.Data;
using Cargo_Management.Models;
using Cargo_Management.Models.RouteModels;
using Cargo_Management.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Route = Cargo_Management.Models.Route;

namespace Cargo_Management.Controllers;

[RoleAuthorize(Role.Admin)]
public class AdminController : Controller
{
    private ApplicationDbContext _context;
    private RoadRoutingService _roadRoutingService;
    
    private List<Vehicle> vehicles = [];
    private List<Cargo> cargos = [];
    private List<Station> stations = [];

    public AdminController(ApplicationDbContext context, RoadRoutingService roadRoutingService)
    {
        _context = context;
        _roadRoutingService = roadRoutingService;
    }
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult AdminCustomers()
    {
        var users = _context.Users.ToList();
        users.RemoveAll(x => x.Role == Role.Admin);
        return View(users);
    }
    
    public IActionResult AdminVehicles()
    {
        var vehicles = _context.Vehicles.ToList();
        return View(vehicles);
    }
    
    public IActionResult AdminCargos()
    {
        var cargos = _context.Cargos.ToList();
        return View(cargos);
    }
    
    public IActionResult AdminStations()
    {
        var stations1 = _context.Stations.ToList();
        return View(stations1);
    }

    [HttpGet]
    public IActionResult CreateStation()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult CreateStation(string stationName, double latitude = 0, double longitude = 0)
    {
        if (string.IsNullOrEmpty(stationName))
        {
            ViewBag.Error = "Station name is required";
            return View();
        }

        if (latitude == 0)
        {
            ViewBag.Error = "Latitude is required";
            return View();
        }

        if (longitude == 0)
        {
            ViewBag.Error = "Longitude is required";
            return View();
        }

        var station = new Station
        {
            Name = stationName,
            Latitude = latitude,
            Longitude = longitude
        };
        
        _context.Stations.Add(station);
        _context.SaveChanges();
        
        return RedirectToAction("AdminStations", "Admin");
    }

    public IActionResult AdminRoutePlan()
    {
        return View();
    }
    
    public async Task<IActionResult> RoutePlan()
    {
        _context.Routes.RemoveRange(_context.Routes);
        await _context.SaveChangesAsync();
        
        stations = _context.Stations
            .AsNoTracking()
            .Select(s => new Station
            {
                Id = s.Id,
                Name = s.Name,
                Latitude = s.Latitude,
                Longitude = s.Longitude,
                Cargos = s.Cargos
                    .Select(c => new Cargo
                    {
                        Id = c.Id,
                        Weight = c.Weight,
                        NumberOf = c.NumberOf,
                        UserId = c.UserId,
                        StationId = c.StationId,
                        CargoName = c.CargoName
                    }).ToList()
            })
            .ToList();
        vehicles = _context.Vehicles
            .AsNoTracking()
            .Select(v => new Vehicle
            {
                Id = v.Id,
                Capacity = v.Capacity,
                IsRented = v.IsRented,
                RentalCost = v.RentalCost
            }).ToList();
        cargos = _context.Cargos
            .AsNoTracking()
            .Select(c => new Cargo
            {
                Id = c.Id,
                Weight = c.Weight,
                NumberOf = c.NumberOf,
                UserId = c.UserId,
                StationId = c.StationId,
                CargoName = c.CargoName
            }).ToList();

        cargos.RemoveAll(x => x.Weight > 1000);
        
        var routePlans = new List<VehiclePathResult>();
        
        var kouLocation = new Location
        {
            Latitude = 40.82202868603779,
            Longitude =  29.921260623058167
        };
        
        stations.RemoveAll(x => x.Cargos.Count == 0);
        
        stations = stations.OrderByDescending(x => 
            _roadRoutingService.GetRoadDistanceKmAsync(
                x.Latitude, x.Longitude , 
                kouLocation.Latitude, kouLocation.Longitude).Result).ToList();

        while (cargos.Count != 0)
        {
            foreach (var station in stations)
            {
                Console.WriteLine($"Station: {station.Name}");
                Console.WriteLine($"Cargos count: {station.Cargos.Count} Vehicles count: {vehicles.Count}");
                if (cargos.Count != 0 && vehicles.Count == 0)
                {
                    var newVehicle = new Vehicle
                    {
                        Capacity = 500,
                        IsRented = true,
                        RentalCost = 200
                    }; 
                    _context.Vehicles.Add(newVehicle);
                    vehicles.Add(newVehicle);
                    await _context.SaveChangesAsync();
                }
            
                if (vehicles.Count == 0 || cargos.Count == 0)
                    break;
            
                if (station.Cargos.Count != 0)
                {
                    var routePlan = await CreateRoutePlan(station);
                    if (routePlan.stations.Count != 0)
                    {
                        routePlans.Add(routePlan);
                    }
                }
            }
        }
        
        return View(routePlans);
    }
    
    
    
    private const double STATION_RADIUS_METERS = 15000;
    public async Task<VehiclePathResult> CreateRoutePlan(Station startingStation)
    {
        var kouLocation = new Location
        {
            Latitude = 40.82202868603779,
            Longitude =  29.921260623058167
        };
        
        var defaultPath = _roadRoutingService.GetRouteAsync(
            startingStation.Latitude, startingStation.Longitude,
                    kouLocation.Latitude, kouLocation.Longitude).Result;
        
        Vehicle? chosenVehicle = vehicles.
            OrderByDescending(x => x.Capacity).ToList().FirstOrDefault();

        var totalWeight = 0;
        
        var routeStations = new List<Station>();
        
        foreach (var station in stations)
        {
            if(station.Cargos.Count == 0)
                continue;
            
            bool nearRoute = defaultPath.Path.Any(p =>
                DistanceMeters(p, new Location
                {
                    Latitude = station.Latitude,
                    Longitude = station.Longitude
                })
                <= STATION_RADIUS_METERS);
            
            var cargosToBeAdded = station.Cargos
                .OrderByDescending(c => c.Weight)
                .ToList();
            
            int stationWeight = cargosToBeAdded.Sum(c => c.Weight);
            
            if(!nearRoute)
                continue;

            while (cargosToBeAdded.Any() &&
                   totalWeight + stationWeight > chosenVehicle.Capacity)
            {
                var removedCargo = cargosToBeAdded.First();
                stationWeight -= removedCargo.Weight;
                cargosToBeAdded.Remove(removedCargo);
            }

            if (cargosToBeAdded.Count == 0)
                continue;
            
            totalWeight += stationWeight;
            routeStations.Add(station);
            chosenVehicle.Cargos.AddRange(cargosToBeAdded);
            station.Cargos.RemoveAll(x => cargosToBeAdded.Any(y => y.Id == x.Id));
            cargos.RemoveAll(x => cargosToBeAdded.Any(y => x.Id == y.Id));
            
        }
        vehicles.Remove(chosenVehicle);
        
        routeStations.Add(new Station
        {
            Name = "Kocaeli University",
            Latitude = kouLocation.Latitude,
            Longitude = kouLocation.Longitude
        });

        var vehiclePathResult = new VehiclePathResult
        {
            stations = routeStations,
            vehicle = chosenVehicle,
            totalWeight = totalWeight
        };
        
        var resultRoute = new Route
        {
            vehicleId = chosenVehicle.Id
        };

        foreach (var station in routeStations)
        {
            if (station.Id != 0)
            {
                resultRoute.routeStations.Add(new RouteStation
                {
                    routeId = resultRoute.Id,
                    stationId = station.Id,
                });
            }
        }

        foreach (var cargo in chosenVehicle.Cargos)
        {
            resultRoute.routeCargos.Add(new RouteCargo
            {
                routeId = resultRoute.Id,
                cargoId = cargo.Id
            });
        }
        _context.Routes.Add(resultRoute);
        await _context.SaveChangesAsync();
        
        vehiclePathResult.routeId = _context.Routes.OrderBy(x => x.Id).Last().Id;
        return vehiclePathResult;
    }
    
    public static double DistanceMeters(Location a, Location b)
    {
        const double R = 6371000;
        double dLat = ToRad(b.Latitude - a.Latitude);
        double dLon = ToRad(b.Longitude - a.Longitude);

        double lat1 = ToRad(a.Latitude);
        double lat2 = ToRad(b.Latitude);

        double h =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(lat1) * Math.Cos(lat2) *
            Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        return R * 2 * Math.Atan2(Math.Sqrt(h), Math.Sqrt(1 - h));
    }
    
    private static double ToRad(double x) => x * Math.PI / 180;

    public IActionResult RouteDetails(int routeId)
    {
        Console.WriteLine($"Route Id: {routeId}");
        var stationIds = _context.RouteStations
            .Where(x => x.routeId == routeId)
            .Select(x => x.stationId)
            .ToList();
        var mapStations = stationIds
            .Select(id => _context.Stations.ToList().First(x => x.Id == id)).ToList();
        
        
        Console.WriteLine($"Station count: {mapStations.Count}");
        
        foreach (var station in mapStations)
        {
            Console.WriteLine($"Lat: {station.Latitude}, Long: {station.Longitude}");
        }
        
        mapStations.Add(new Station
        {
            Name = "Kocaeli University",
            Latitude = 40.82202868603779,
            Longitude =  29.921260623058167
        });
        
        return View(mapStations);
    }
}