using SupportHub.Data.Entities;
using SupportHub.Shared.Constants;
using SupportHub.Shared.DTOs;
using SupportHub.Shared.Enums;

namespace SupportHub.Business.Rules;


public static class TicketPermissions
{
    private static bool IsOwner(UserContext u, Ticket t) =>
        u.Role == Roles.User && t.CreatedByUserId == u.UserId;

    private static bool IsAssignedAgent(UserContext u, Ticket t) =>
        u.Role == Roles.SupportAgent && t.AssignedAgentId == u.UserId;

    public static bool CanView(UserContext u, Ticket t) =>
        u.Role == Roles.Admin || IsOwner(u, t) || IsAssignedAgent(u, t);

    public static bool CanPerformTransition(UserContext u, Ticket t, TicketStatus target) => target switch
    {
        TicketStatus.InProgress or TicketStatus.Resolved => u.Role == Roles.Admin || IsAssignedAgent(u, t),
        TicketStatus.Closed => u.Role == Roles.Admin,
        _ => false 
    };

    public static TicketActions GetActions(UserContext u, Ticket t)
    {
        var isAdmin = u.Role == Roles.Admin;
        var closed = t.Status == TicketStatus.Closed;

        bool Can(TicketStatus target) =>
            CanPerformTransition(u, t, target) && TicketWorkflow.CanTransition(t.Status, target);

        return new TicketActions(
            CanEdit: (isAdmin && !closed) || (IsOwner(u, t) && t.Status == TicketStatus.Open),
            CanAssign: isAdmin && (t.Status == TicketStatus.Open || t.Status == TicketStatus.Assigned),
            CanStartWork: Can(TicketStatus.InProgress),
            CanResolve: Can(TicketStatus.Resolved),
            CanClose: Can(TicketStatus.Closed),
            CanDelete: isAdmin,
            CanComment: !closed && (IsOwner(u, t) || IsAssignedAgent(u, t)));
    }
}
