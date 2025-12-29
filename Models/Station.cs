using System.ComponentModel.DataAnnotations.Schema;
using Cargo_Management.Models.RouteModels;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Cargo_Management.Models;

public class Station
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public List<Cargo> Cargos { get; set; } = [];
    
}