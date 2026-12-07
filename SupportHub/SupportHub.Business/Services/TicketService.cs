using SupportHub.Business.Common;
using SupportHub.Business.Interfaces;
using SupportHub.Business.Rules;
using SupportHub.Data.Entities;
using SupportHub.Data.Repositories;
using SupportHub.Shared.Constants;
using SupportHub.Shared.DTOs;
using SupportHub.Shared.Enums;
using SupportHub.Shared.Extensions;

namespace SupportHub.Business.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _tickets;
    private readonly IRepository<Category, int> _categories;
    private readonly IUserRepository _users;

    public TicketService(ITicketRepository tickets, IRepository<Category, int> categories, IUserRepository users)
    {
        _tickets = tickets;
        _categories = categories;
        _users = users;
    }

    // ---------- Create ----------
    public async Task<ServiceResult<int>> CreateAsync(UserContext user, TicketInputDto input)
    {
        if (user.Role != Roles.User)
            return ServiceResult<int>.Fail(ServiceErrorType.Forbidden, "Only users can create tickets.");

        var invalid = await ValidateInputAsync(input);
        if (invalid is not null)
            return ServiceResult<int>.Fail(ServiceErrorType.Validation, invalid);

        var ticket = new Ticket
        {
            Title = input.Title.Trim(),
            Description = input.Description.Trim(),
            Priority = input.Priority,
            CategoryId = input.CategoryId,
            // These four are never taken from the form:
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = user.UserId,
            AssignedAgentId = null
        };

        await _tickets.AddAsync(ticket);
        await _tickets.SaveChangesAsync();
        return ServiceResult<int>.Ok(ticket.Id);
    }

    // ---------- Read ----------
    public async Task<ServiceResult<List<Ticket>>> GetTicketsAsync(UserContext user, TicketStatus? status)
    {
        List<Ticket> list;
        switch (user.Role)
        {
            case Roles.Admin:
                list = await _tickets.GetTicketsAsync(null, null, status);
                break;
            case Roles.User:
                list = await _tickets.GetTicketsAsync(user.UserId, null, status);
                break;
            case Roles.SupportAgent:
                list = await _tickets.GetTicketsAsync(null, user.UserId, status);
                break;
            default:
                return ServiceResult<List<Ticket>>.Fail(ServiceErrorType.Forbidden, "You cannot access tickets.");
        }

        return ServiceResult<List<Ticket>>.Ok(list);
    }

    public async Task<ServiceResult<Ticket>> GetDetailsAsync(UserContext user, int id)
    {
        var (ticket, failure) = await LoadViewableAsync(user, id);
        return failure is not null ? ServiceResult<Ticket>.From(failure) : ServiceResult<Ticket>.Ok(ticket!);
    }

    public TicketActions GetActions(UserContext user, Ticket ticket) => TicketPermissions.GetActions(user, ticket);

    // ---------- Edit ----------
    public async Task<ServiceResult<Ticket>> GetForEditAsync(UserContext user, int id)
    {
        var (ticket, failure) = await LoadViewableAsync(user, id);
        if (failure is not null) return ServiceResult<Ticket>.From(failure);

        if (!TicketPermissions.GetActions(user, ticket!).CanEdit)
            return ServiceResult<Ticket>.From(EditDenied(user, ticket!));

        return ServiceResult<Ticket>.Ok(ticket!);
    }

    public async Task<ServiceResult> UpdateAsync(UserContext user, int id, TicketInputDto input)
    {
        var (ticket, failure) = await LoadViewableAsync(user, id);
        if (failure is not null) return failure;

        if (!TicketPermissions.GetActions(user, ticket!).CanEdit)
            return EditDenied(user, ticket!);

        var invalid = await ValidateInputAsync(input);
        if (invalid is not null)
            return ServiceResult.Fail(ServiceErrorType.Validation, invalid);

        // Only these four fields can change here. Status, owner, agent and date are untouched.
        ticket!.Title = input.Title.Trim();
        ticket.Description = input.Description.Trim();
        ticket.Priority = input.Priority;
        ticket.CategoryId = input.CategoryId;

        await _tickets.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // ---------- Assign ----------
    public async Task<ServiceResult> AssignAgentAsync(UserContext user, int id, string agentId)
    {
        if (user.Role != Roles.Admin)
            return ServiceResult.Fail(ServiceErrorType.Forbidden, "Only admins can assign a support agent.");

        var ticket = await _tickets.GetByIdAsync(id);
        if (ticket is null)
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Ticket not found.");

        if (!TicketPermissions.GetActions(user, ticket).CanAssign)
            return ServiceResult.Fail(ServiceErrorType.Conflict,
                "An agent can only be assigned while the ticket is Open or Assigned.");

        if (string.IsNullOrWhiteSpace(agentId) || !await _users.IsInRoleAsync(agentId, Roles.SupportAgent))
            return ServiceResult.Fail(ServiceErrorType.Validation, "Please select a valid support agent.");

        ticket.AssignedAgentId = agentId;
        ticket.Status = TicketStatus.Assigned; // Open → Assigned, or a re-assignment while still Assigned

        await _tickets.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // ---------- Status ----------
    public Task<ServiceResult> StartWorkAsync(UserContext user, int id) => TransitionAsync(user, id, TicketStatus.InProgress);
    public Task<ServiceResult> ResolveAsync(UserContext user, int id) => TransitionAsync(user, id, TicketStatus.Resolved);
    public Task<ServiceResult> CloseAsync(UserContext user, int id) => TransitionAsync(user, id, TicketStatus.Closed);

    private async Task<ServiceResult> TransitionAsync(UserContext user, int id, TicketStatus target)
    {
        var ticket = await _tickets.GetByIdAsync(id);
        if (ticket is null)
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Ticket not found.");

        if (!TicketPermissions.CanView(user, ticket) || !TicketPermissions.CanPerformTransition(user, ticket, target))
            return ServiceResult.Fail(ServiceErrorType.Forbidden, "You are not allowed to perform this action on this ticket.");

        if (!TicketWorkflow.CanTransition(ticket.Status, target))
            return ServiceResult.Fail(ServiceErrorType.Conflict,
                $"A ticket cannot move from {ticket.Status.ToDisplayName()} to {target.ToDisplayName()}.");

        ticket.Status = target;
        await _tickets.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // ---------- Delete ----------
    public async Task<ServiceResult> DeleteAsync(UserContext user, int id)
    {
        if (user.Role != Roles.Admin)
            return ServiceResult.Fail(ServiceErrorType.Forbidden, "Only admins can delete tickets.");

        var ticket = await _tickets.GetByIdAsync(id);
        if (ticket is null)
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Ticket not found.");

        _tickets.Remove(ticket); // its comments are removed by the cascade rule in ApplicationDbContext
        await _tickets.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<List<Category>> GetCategoriesAsync() =>
        (await _categories.GetAllAsync()).OrderBy(c => c.Name).ToList();

    // ---------- Helpers ----------
    private async Task<(Ticket? Ticket, ServiceResult? Failure)> LoadViewableAsync(UserContext user, int id)
    {
        var ticket = await _tickets.GetWithDetailsAsync(id);
        if (ticket is null)
            return (null, ServiceResult.Fail(ServiceErrorType.NotFound, "Ticket not found."));

        if (!TicketPermissions.CanView(user, ticket))
            return (null, ServiceResult.Fail(ServiceErrorType.Forbidden, "You do not have access to this ticket."));

        return (ticket, null);
    }

    private static ServiceResult EditDenied(UserContext user, Ticket ticket)
    {
        if (ticket.Status == TicketStatus.Closed)
            return ServiceResult.Fail(ServiceErrorType.Conflict, "Closed tickets cannot be edited.");

        if (user.Role == Roles.User)
            return ServiceResult.Fail(ServiceErrorType.Conflict, "You can only edit a ticket while it is still Open.");

        return ServiceResult.Fail(ServiceErrorType.Forbidden, "You are not allowed to edit this ticket.");
    }

    /// <summary>Returns an error message, or null when the input is valid (defence in depth; the form model validates too).</summary>
    private async Task<string?> ValidateInputAsync(TicketInputDto input)
    {
        if (string.IsNullOrWhiteSpace(input.Title) || input.Title.Trim().Length > 200)
            return "Title is required and must be at most 200 characters.";

        if (string.IsNullOrWhiteSpace(input.Description) || input.Description.Trim().Length > 4000)
            return "Description is required and must be at most 4000 characters.";

        if (!Enum.IsDefined(input.Priority))
            return "Please select a valid priority.";

        if (input.CategoryId is not null && !await _categories.AnyAsync(c => c.Id == input.CategoryId))
            return "The selected category does not exist.";

        return null;
    }
}
