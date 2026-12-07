using Microsoft.AspNetCore.Mvc;
using SupportHub.Business.Common;
using SupportHub.Shared.DTOs;
using SupportHub.Shared.Extensions;

namespace SupportHub.Web.Controllers;

public abstract class AppController : Controller
{
    protected UserContext CurrentUser => User.ToUserContext();

    protected IActionResult? HardFailure(ServiceResult result)
    {
        if (result.ErrorType == ServiceErrorType.NotFound) return NotFound();
        if (result.ErrorType == ServiceErrorType.Forbidden) return Forbid();
        return null;
    }

    protected IActionResult Failure(ServiceResult result, string action, object? routeValues = null)
    {
        var hard = HardFailure(result);
        if (hard is not null) return hard;

        TempData["Error"] = result.Error;
        return RedirectToAction(action, routeValues);
    }

    protected void AddModelErrors(ServiceResult result)
    {
        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error);
    }
}
