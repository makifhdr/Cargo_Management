namespace Cargo_Management.Models;

public class User
{
    public int Id { get; set; }

    public string Email { get; set; }
    public string UserName { get; set; }
    public string PasswordHash { get; set; }
    public Role Role { get; set; }
    
    public List<Cargo> Cargos { get; set; }
}

public enum Role
{
    Null = 0,
    Admin = 1,
    Customer = 2
}