using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Business.Interfaces;
using SupportHub.Shared.Constants;
using SupportHub.Shared.Enums;
using SupportHub.Api.Models;

namespace SupportHub.Api.Controllers;

[Authorize(Roles = Roles.TicketUsers)]
[Route("api/tickets")]
public class TicketsApiController : ApiBaseController
{
    private readonly ITicketService _tickets;

    public TicketsApiController(ITicketService tickets) => _tickets = tickets;

    /// <summary>Admin: all tickets. User: own tickets. SupportAgent: assigned tickets. Optional ?status=Open</summary>
    [HttpGet]
    public async Task<ActionResult<List<TicketSummaryResponse>>> List([FromQuery] TicketStatus? status)
    {
        var result = await _tickets.GetTicketsAsync(CurrentUser, status);
        if (!result.Succeeded) return Fail(result);

        return result.Value!.Select(t => t.ToSummary()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDetailsResponse>> GetById(int id)
    {
        var result = await _tickets.GetDetailsAsync(CurrentUser, id);
        if (!result.Succeeded) return Fail(result);

        var ticket = result.Value!;
        return ticket.ToDetails(_tickets.GetActions(CurrentUser, ticket));
    }

    [Authorize(Roles = Roles.User)]
    [HttpPost]
    public async Task<ActionResult<TicketDetailsResponse>> Create(TicketRequest request)
    {
        var result = await _tickets.CreateAsync(CurrentUser, request.ToDto());
        if (!result.Succeeded) return Fail(result);

        var created = await _tickets.GetDetailsAsync(CurrentUser, result.Value);
        var ticket = created.Value!;
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id },
            ticket.ToDetails(_tickets.GetActions(CurrentUser, ticket)));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TicketRequest request)
    {
        var result = await _tickets.UpdateAsync(CurrentUser, id, request.ToDto());
        return result.Succeeded ? NoContent() : Fail(result);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("{id:int}/assign")]
    public async Task<IActionResult> Assign(int id, AssignAgentRequest request)
    {
        var result = await _tickets.AssignAgentAsync(CurrentUser, id, request.AgentId!);
        return result.Succeeded ? NoContent() : Fail(result);
    }

    [HttpPost("{id:int}/start")]
    public async Task<IActionResult> Start(int id)
    {
        var result = await _tickets.StartWorkAsync(CurrentUser, id);
        return result.Succeeded ? NoContent() : Fail(result);
    }

    [HttpPost("{id:int}/resolve")]
    public async Task<IActionResult> Resolve(int id)
    {
        var result = await _tickets.ResolveAsync(CurrentUser, id);
        return result.Succeeded ? NoContent() : Fail(result);
    }

    [HttpPost("{id:int}/close")]
    public async Task<IActionResult> Close(int id)
    {
        var result = await _tickets.CloseAsync(CurrentUser, id);
        return result.Succeeded ? NoContent() : Fail(result);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _tickets.DeleteAsync(CurrentUser, id);
        return result.Succeeded ? NoContent() : Fail(result);
    }

    [HttpGet("~/api/categories")]
    public async Task<ActionResult<List<CategoryResponse>>> Categories() =>
        (await _tickets.GetCategoriesAsync()).Select(c => c.ToResponse()).ToList();
}
