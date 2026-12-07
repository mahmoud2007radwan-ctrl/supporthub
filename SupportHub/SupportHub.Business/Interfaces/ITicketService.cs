using SupportHub.Business.Common;
using SupportHub.Data.Entities;
using SupportHub.Shared.DTOs;
using SupportHub.Shared.Enums;

namespace SupportHub.Business.Interfaces;

public interface ITicketService
{
    Task<ServiceResult<int>> CreateAsync(UserContext user, TicketInputDto input);
    Task<ServiceResult<List<Ticket>>> GetTicketsAsync(UserContext user, TicketStatus? status);
    Task<ServiceResult<Ticket>> GetDetailsAsync(UserContext user, int id);
    TicketActions GetActions(UserContext user, Ticket ticket);

    Task<ServiceResult<Ticket>> GetForEditAsync(UserContext user, int id);
    Task<ServiceResult> UpdateAsync(UserContext user, int id, TicketInputDto input);

    Task<ServiceResult> AssignAgentAsync(UserContext user, int id, string agentId);
    Task<ServiceResult> StartWorkAsync(UserContext user, int id);
    Task<ServiceResult> ResolveAsync(UserContext user, int id);
    Task<ServiceResult> CloseAsync(UserContext user, int id);
    Task<ServiceResult> DeleteAsync(UserContext user, int id);

    Task<List<Category>> GetCategoriesAsync();
}
