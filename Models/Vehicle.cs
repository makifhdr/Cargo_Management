using System.ComponentModel.DataAnnotations.Schema;
using Cargo_Management.Models.RouteModels;

namespace Cargo_Management.Models;

public class Vehicle
{
    public int Id { get; set; }
    public double Capacity { get; set; }
    public bool IsRented { get; set; }
    public double RentalCost { get; set; }

    [NotMapped] public List<Cargo> Cargos { get; set; } = [];
    
    [NotMapped]
    public Location StartLocation { get; set; }
    
    public void AddCargo(Cargo cargo)
    {
        Cargos.Add(cargo);
    }
    
    //Rota planlama: En uzaktan en yakına doğru
}