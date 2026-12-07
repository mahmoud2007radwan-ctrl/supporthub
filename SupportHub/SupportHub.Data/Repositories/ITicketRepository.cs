using SupportHub.Data.Entities;
using SupportHub.Shared.Enums;

namespace SupportHub.Data.Repositories;

public interface ITicketRepository : IRepository<Ticket, int>
{
    Task<Ticket?> GetWithDetailsAsync(int id);

    Task<List<Ticket>> GetTicketsAsync(string? createdByUserId, string? assignedAgentId, TicketStatus? status);
}
