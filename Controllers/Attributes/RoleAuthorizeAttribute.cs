using Cargo_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Cargo_Management.Controllers.Attributes;

public class RoleAuthorizeAttribute : ActionFilterAttribute
{
    private readonly Role _role;

    public RoleAuthorizeAttribute(Role role)
    {
        _role = role;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        Enum.TryParse(context.HttpContext.User.FindFirst("Role")?.Value, out Role role) ;

        if (role != _role)
        {
            context.Result = new RedirectToActionResult(
                "AccessDenied", "Account", null);
        }

        if (role == Role.Null)
        {
            context.Result = new RedirectToActionResult(
                "Login", "Account", null);
        }
    }
}