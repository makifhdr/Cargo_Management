using System.Security.Claims;
using Cargo_Management.Data;
using Cargo_Management.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace Cargo_Management.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _db;
    
    public AccountController(ApplicationDbContext db)
    {
        _db = db;
    }
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity is { IsAuthenticated: true } || IsLoggedIn())
            return RedirectToAction("Index", "Home");

        return View();
    }
    
    [HttpPost]
    public IActionResult Register(string email, string username, string password, string confirmPassword)
    {
        if (IsLoggedIn())
            return RedirectToAction("Index", "Home");
        
        if (password != confirmPassword)
        {
            ViewBag.Error = "Passwords do not match.";
            return View();
        }
        
        if (_db.Users.Any(u => u.Email == email))
        {
            ViewBag.Error = "E-mail is already in use.";
            return View();
        }

        var user = new User
        {
            Email = email,
            UserName = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = Role.Customer
        };

        _db.Users.Add(user);
        _db.SaveChanges();

        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity is { IsAuthenticated: true } || IsLoggedIn())
        {
            var role = User.Claims.Where(x => x.Type == "Role").
                Select(x => x.Value).FirstOrDefault();
            Enum.TryParse(role, out Role roleEnum);
        
            return roleEnum == Role.Admin ? RedirectToAction("Index", "Admin") 
                : RedirectToAction("Index", "Customer");
        }

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = _db.Users.SingleOrDefault(u => u.Email == email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            ViewBag.Error = "E-mail or password is incorrect.";
            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim("UserId", user.Id.ToString()),
            new Claim("Role", user.Role.ToString())
        };

        var identity = new ClaimsIdentity(claims, "MyCookieAuth");

        await HttpContext.SignInAsync("MyCookieAuth", new ClaimsPrincipal(identity));

        return user.Role == Role.Admin ? RedirectToAction("Index", "Admin") 
            : RedirectToAction("Index", "Customer",user.Id);
    }
    
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("MyCookieAuth");
        return RedirectToAction("Login");
    }
    private bool IsLoggedIn()
    {
        return User.Identity is { IsAuthenticated: true };
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}