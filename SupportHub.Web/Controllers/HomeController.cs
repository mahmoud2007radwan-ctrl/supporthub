using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Shared.Constants;
using SupportHub.Web.Models;

namespace SupportHub.Web.Controllers;

public class HomeController : AppController
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToAction("Login", "Account");

        return CurrentUser.Role switch
        {
            Roles.SuperAdmin => RedirectToAction("Index", "SuperAdmin"),
            Roles.Admin => RedirectToAction("Index", "Admin"),
            _ => RedirectToAction("Index", "Ticket")
        };
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View("Error", new ErrorViewModel());

    [AllowAnonymous]
    public IActionResult HttpStatus(int code)
    {
        var model = code switch
        {
            404 => new ErrorViewModel { Code = 404, Title = "Page not found", Message = "The page or record you are looking for does not exist." },
            403 => new ErrorViewModel { Code = 403, Title = "Access denied", Message = "You do not have permission to view this page." },
            401 => new ErrorViewModel { Code = 401, Title = "Sign in required", Message = "Please sign in to continue." },
            _ => new ErrorViewModel { Code = code, Title = "Something went wrong", Message = "An unexpected error occurred. Please try again." }
        };

        Response.StatusCode = code;
        return View("Error", model);
    }
}
