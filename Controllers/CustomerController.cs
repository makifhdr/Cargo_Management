using Cargo_Management.Controllers.Attributes;
using Cargo_Management.Data;
using Cargo_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cargo_Management.Controllers;

[RoleAuthorize(Role.Customer)]
public class CustomerController : Controller
{
    private ApplicationDbContext _context;

    public CustomerController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        int.TryParse(User.Claims.Where(x => x.Type == "UserId").
            Select(x => x.Value).FirstOrDefault(), out var userId);
        var cargos = _context.Cargos
            .Where(c => c.UserId == userId)
            .ToList();

        var viewTuple = cargos
            .Select(c => (
                Cargo: c,
                RouteId: _context.Routes
                    .Where(r => r.routeCargos.Any(rc => rc.cargoId == c.Id))
                    .Select(r => r.Id)
                    .FirstOrDefault()
            ))
            .ToList();

        return View(viewTuple);
    }
    
    [HttpGet]
    public IActionResult CreateCargo()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CreateCargo(string cargoName, int weight, int numberOf, int userId, int startingStationId = 0)
    {
        if (string.IsNullOrWhiteSpace(cargoName))
        {
            ViewBag.Error = "Invalid cargo name.";
            return View();
        }
        
        if(weight < 1)
        {
            ViewBag.Error = "Weight must be greater than or equal to 1.";
            return View();
        }
        
        if(numberOf < 1)
        {
            ViewBag.Error = "Number of packages must be greater than or equal to 1.";
            return View();
        }
        
        if(startingStationId == 0)
        {
            ViewBag.Error = "Invalid starting station id.";
            return View();
        }

        var cargo = new Cargo
        {
            CargoName =  cargoName,
            Weight = weight,
            NumberOf = numberOf,
            UserId = userId,
            StationId = startingStationId
        };
        
        _context.Cargos.Add(cargo);
        _context.SaveChanges();

        return RedirectToAction("Index", "Customer");
    }
    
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