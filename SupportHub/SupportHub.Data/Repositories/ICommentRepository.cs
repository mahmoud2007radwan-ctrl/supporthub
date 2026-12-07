using SupportHub.Data.Entities;

namespace SupportHub.Data.Repositories;

public interface ICommentRepository : IRepository<Comment, int>
{
    Task<List<Comment>> GetByTicketAsync(int ticketId);

    Task<Comment?> GetWithTicketAsync(int id);
}
