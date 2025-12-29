using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Cargo_Management.Models;
using Microsoft.AspNetCore.Authorization;

namespace Cargo_Management.Controllers;

public class HomeController : Controller
{
    [Authorize]
    public IActionResult Index()
    {
        var role = User.Claims.Where(x => x.Type == "Role").
            Select(x => x.Value).FirstOrDefault();
        var userId = User.Claims.Where(x => x.Type == "UserId").
            Select(x => x.Value).FirstOrDefault();
        Enum.TryParse(role, out Role roleEnum);
        
        return roleEnum == Role.Admin ? RedirectToAction("Index", "Admin") 
            : RedirectToAction("Index", "Customer");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}