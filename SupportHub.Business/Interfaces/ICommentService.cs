using SupportHub.Business.Common;
using SupportHub.Data.Entities;
using SupportHub.Shared.DTOs;

namespace SupportHub.Business.Interfaces;

public interface ICommentService
{
    Task<ServiceResult<List<Comment>>> GetForTicketAsync(UserContext user, int ticketId);
    Task<ServiceResult> AddAsync(UserContext user, int ticketId, string content);

    Task<ServiceResult<int>> DeleteAsync(UserContext user, int commentId);
}
