using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SupportHub.Business.Interfaces;
using SupportHub.Shared.Constants;
using SupportHub.Shared.Enums;
using SupportHub.Web.Models;

namespace SupportHub.Web.Controllers;

[Authorize(Roles = Roles.TicketUsers)]
public class TicketController : AppController
{
    private readonly ITicketService _tickets;
    private readonly ICommentService _comments;
    private readonly IAdminService _adminService;

    public TicketController(ITicketService tickets, ICommentService comments, IAdminService adminService)
    {
        _tickets = tickets;
        _comments = comments;
        _adminService = adminService;
    }

    public async Task<IActionResult> Index(TicketStatus? status)
    {
        var result = await _tickets.GetTicketsAsync(CurrentUser, status);
        if (!result.Succeeded) return HardFailure(result) ?? Forbid();

        return View(new TicketIndexViewModel { Tickets = result.Value!, Status = status });
    }

    public async Task<IActionResult> Details(int id)
    {
        var result = await _tickets.GetDetailsAsync(CurrentUser, id);
        if (!result.Succeeded) return HardFailure(result) ?? Forbid();

        var ticket = result.Value!;
        var commentsResult = await _comments.GetForTicketAsync(CurrentUser, id);

        return View(new TicketDetailsViewModel
        {
            Ticket = ticket,
            Actions = _tickets.GetActions(CurrentUser, ticket),
            Comments = commentsResult.Succeeded ? commentsResult.Value! : new()
        });
    }

    [Authorize(Roles = Roles.User)]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new TicketCreateModel { Categories = await LoadCategoriesAsync() };
        return View(model);
    }

    [Authorize(Roles = Roles.User)]
    [HttpPost]
    public async Task<IActionResult> Create(TicketCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _tickets.CreateAsync(CurrentUser, model.ToDto());
            if (result.Succeeded)
            {
                TempData["Success"] = "Your ticket was created.";
                return RedirectToAction(nameof(Details), new { id = result.Value });
            }

            var hard = HardFailure(result);
            if (hard is not null) return hard;
            AddModelErrors(result);
        }

        model.Categories = await LoadCategoriesAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _tickets.GetForEditAsync(CurrentUser, id);
        if (!result.Succeeded) return Failure(result, nameof(Details), new { id });

        var ticket = result.Value!;
        ViewData["TicketId"] = id;
        return View(new TicketEditModel
        {
            Title = ticket.Title,
            Description = ticket.Description,
            Priority = ticket.Priority,
            CategoryId = ticket.CategoryId,
            Categories = await LoadCategoriesAsync()
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, TicketEditModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _tickets.UpdateAsync(CurrentUser, id, model.ToDto());
            if (result.Succeeded)
            {
                TempData["Success"] = "Ticket updated.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var hard = HardFailure(result);
            if (hard is not null) return hard;
            AddModelErrors(result);
        }

        ViewData["TicketId"] = id;
        model.Categories = await LoadCategoriesAsync();
        return View(model);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet]
    public async Task<IActionResult> AssignAgent(int id)
    {
        var result = await _tickets.GetDetailsAsync(CurrentUser, id);
        if (!result.Succeeded) return HardFailure(result) ?? Forbid();

        if (!_tickets.GetActions(CurrentUser, result.Value!).CanAssign)
            return Failure(Business.Common.ServiceResult.Fail(Business.Common.ServiceErrorType.Conflict,
                "An agent can only be assigned while the ticket is Open or Assigned."), nameof(Details), new { id });

        return View(await BuildAssignModelAsync(result.Value!, result.Value!.AssignedAgentId));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    public async Task<IActionResult> AssignAgent(int id, AssignAgentModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _tickets.AssignAgentAsync(CurrentUser, id, model.AgentId!);
            if (result.Succeeded)
            {
                TempData["Success"] = "Support agent assigned.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var hard = HardFailure(result);
            if (hard is not null) return hard;
            AddModelErrors(result);
        }

        var details = await _tickets.GetDetailsAsync(CurrentUser, id);
        if (!details.Succeeded) return HardFailure(details) ?? Forbid();

        var fresh = await BuildAssignModelAsync(details.Value!, model.AgentId);
        return View(fresh);
    }

    [HttpPost]
    public async Task<IActionResult> StartWork(int id) =>
        await RunStatusAction(id, _tickets.StartWorkAsync(CurrentUser, id), "Work started on the ticket.");

    [HttpPost]
    public async Task<IActionResult> Resolve(int id) =>
        await RunStatusAction(id, _tickets.ResolveAsync(CurrentUser, id), "Ticket marked as resolved.");

    [HttpPost]
    public async Task<IActionResult> Close(int id) =>
        await RunStatusAction(id, _tickets.CloseAsync(CurrentUser, id), "Ticket closed.");

    private async Task<IActionResult> RunStatusAction(int id, Task<Business.Common.ServiceResult> action, string successMessage)
    {
        var result = await action;
        if (!result.Succeeded) return Failure(result, nameof(Details), new { id });

        TempData["Success"] = successMessage;
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _tickets.GetDetailsAsync(CurrentUser, id);
        if (!result.Succeeded) return HardFailure(result) ?? Forbid();
        return View(result.Value);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _tickets.DeleteAsync(CurrentUser, id);
        if (!result.Succeeded) return Failure(result, nameof(Index));

        TempData["Success"] = "Ticket deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IEnumerable<SelectListItem>> LoadCategoriesAsync() =>
        (await _tickets.GetCategoriesAsync()).Select(c => new SelectListItem(c.Name, c.Id.ToString()));

    private async Task<AssignAgentModel> BuildAssignModelAsync(Data.Entities.Ticket ticket, string? selectedAgentId)
    {
        var agents = await _adminService.GetAgentsAsync();
        return new AssignAgentModel
        {
            AgentId = selectedAgentId,
            Ticket = ticket,
            Agents = agents.Select(a => new SelectListItem($"{a.FullName} ({a.Email})", a.Id))
        };
    }
}
