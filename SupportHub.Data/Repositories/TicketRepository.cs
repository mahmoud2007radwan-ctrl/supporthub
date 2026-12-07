using Microsoft.EntityFrameworkCore;
using SupportHub.Data.Entities;
using SupportHub.Shared.Enums;

namespace SupportHub.Data.Repositories;

public class TicketRepository : Repository<Ticket, int>, ITicketRepository
{
    public TicketRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Ticket?> GetWithDetailsAsync(int id) =>
        await Context.Tickets
            .Include(t => t.Category)
            .Include(t => t.CreatedByUser)
            .Include(t => t.AssignedAgent)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<List<Ticket>> GetTicketsAsync(string? createdByUserId, string? assignedAgentId, TicketStatus? status)
    {
        IQueryable<Ticket> query = Context.Tickets
            .AsNoTracking()
            .Include(t => t.Category)
            .Include(t => t.CreatedByUser)
            .Include(t => t.AssignedAgent);

        if (createdByUserId is not null)
            query = query.Where(t => t.CreatedByUserId == createdByUserId);

        if (assignedAgentId is not null)
            query = query.Where(t => t.AssignedAgentId == assignedAgentId);

        if (status is not null)
            query = query.Where(t => t.Status == status);

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }
}
