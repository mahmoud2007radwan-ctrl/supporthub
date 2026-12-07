using SupportHub.Shared.Enums;

namespace SupportHub.Business.Rules;

/// <summary>The only valid status transitions. Open → Assigned → InProgress → Resolved → Closed.</summary>
public static class TicketWorkflow
{
    private static readonly Dictionary<TicketStatus, TicketStatus[]> Allowed = new()
    {
        [TicketStatus.Open] = new[] { TicketStatus.Assigned },
        [TicketStatus.Assigned] = new[] { TicketStatus.InProgress },
        [TicketStatus.InProgress] = new[] { TicketStatus.Resolved },
        [TicketStatus.Resolved] = new[] { TicketStatus.Closed },
        [TicketStatus.Closed] = Array.Empty<TicketStatus>()
    };

    public static bool CanTransition(TicketStatus from, TicketStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);
}
