namespace Cargo_Management.Models;

public class Cargo
{
    public int Id { get; set; }
    public int Weight { get; set; }
    public int NumberOf { get; set; }
    public int UserId { get; set; }
    public int StationId { get; set; }
    
    public string CargoName { get; set; }
    
}