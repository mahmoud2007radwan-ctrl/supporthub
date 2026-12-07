using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Business.Interfaces;
using SupportHub.Shared.Constants;
using SupportHub.Shared.DTOs;
using SupportHub.Web.Models;

namespace SupportHub.Web.Controllers;

[Authorize(Roles = Roles.SuperAdmin)]
public class SuperAdminController : AppController
{
    private readonly ISuperAdminService _superAdminService;

    public SuperAdminController(ISuperAdminService superAdminService) => _superAdminService = superAdminService;

    public async Task<IActionResult> Index()
    {
        var admins = await _superAdminService.GetAdminsAsync();
        return View(admins);
    }

    public async Task<IActionResult> Admins() => View(await _superAdminService.GetAdminsAsync());

    [HttpGet]
    public IActionResult CreateAdmin() => View(new AdminCreateModel());

    [HttpPost]
    public async Task<IActionResult> CreateAdmin(AdminCreateModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _superAdminService.CreateAdminAsync(
            CurrentUser, new CreateAccountDto(model.FullName, model.Email, model.Password));

        if (!result.Succeeded)
        {
            var hard = HardFailure(result);
            if (hard is not null) return hard;
            AddModelErrors(result);
            return View(model);
        }

        TempData["Success"] = $"Admin account for {model.Email.Trim()} was created.";
        return RedirectToAction(nameof(Admins));
    }
}
