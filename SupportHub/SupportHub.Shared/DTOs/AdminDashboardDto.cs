namespace SupportHub.Shared.DTOs;

public record AdminDashboardDto(
    int TotalTickets,
    int OpenTickets,
    int AssignedTickets,
    int InProgressTickets,
    int ResolvedTickets,
    int ClosedTickets,
    int UserCount,
    int AgentCount);
