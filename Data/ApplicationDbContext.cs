using Cargo_Management.Models;
using Microsoft.EntityFrameworkCore;
using Route = Cargo_Management.Models.Route;

namespace Cargo_Management.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    
    public DbSet<Cargo> Cargos { get; set; }
    
    public DbSet<Vehicle> Vehicles { get; set; }
    
    public DbSet<Station> Stations { get; set; }
    
    public DbSet<Route> Routes { get; set; }
    
    public DbSet<RouteCargo> RouteCargos { get; set; }
    
    public DbSet<RouteStation> RouteStations { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>();
    }
}