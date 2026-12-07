using Microsoft.EntityFrameworkCore;
using SupportHub.Data.Entities;

namespace SupportHub.Data.Repositories;

public class CommentRepository : Repository<Comment, int>, ICommentRepository
{
    public CommentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<List<Comment>> GetByTicketAsync(int ticketId) =>
        await Context.Comments
            .AsNoTracking()
            .Include(c => c.User)
            .Where(c => c.TicketId == ticketId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

    public async Task<Comment?> GetWithTicketAsync(int id) =>
        await Context.Comments
            .Include(c => c.Ticket)
            .FirstOrDefaultAsync(c => c.Id == id);
}
