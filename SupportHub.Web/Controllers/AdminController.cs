using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Business.Common;
using SupportHub.Business.Interfaces;
using SupportHub.Shared.Constants;
using SupportHub.Shared.DTOs;
using SupportHub.Web.Models;

namespace SupportHub.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController : AppController
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService) => _adminService = adminService;

    public async Task<IActionResult> Index() => View(await _adminService.GetDashboardAsync());

    public async Task<IActionResult> Users() => View(await _adminService.GetUsersAsync());

    public async Task<IActionResult> Agents() => View(await _adminService.GetAgentsAsync());

    [HttpGet]
    public IActionResult CreateUser() => View(new UserCreateModel());

    [HttpPost]
    public async Task<IActionResult> CreateUser(UserCreateModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _adminService.CreateUserAsync(
            CurrentUser, new CreateAccountDto(model.FullName, model.Email, model.Password));

        return HandleCreateResult(result, model, "User", nameof(Users), model.Email);
    }

    [HttpGet]
    public IActionResult CreateAgent() => View(new AgentCreateModel());

    [HttpPost]
    public async Task<IActionResult> CreateAgent(AgentCreateModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _adminService.CreateAgentAsync(
            CurrentUser, new CreateAccountDto(model.FullName, model.Email, model.Password));

        return HandleCreateResult(result, model, "Support agent", nameof(Agents), model.Email);
    }

    private IActionResult HandleCreateResult(ServiceResult result, CreateAccountModelBase model, string label, string listAction, string email)
    {
        if (!result.Succeeded)
        {
            var hard = HardFailure(result);
            if (hard is not null) return hard;
            AddModelErrors(result);
            return View(model);
        }

        TempData["Success"] = $"{label} account for {email.Trim()} was created.";
        return RedirectToAction(listAction);
    }
}
