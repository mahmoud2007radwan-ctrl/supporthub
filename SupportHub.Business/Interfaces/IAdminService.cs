using SupportHub.Business.Common;
using SupportHub.Data.Entities;
using SupportHub.Shared.DTOs;

namespace SupportHub.Business.Interfaces;

public interface IAdminService
{
    Task<AdminDashboardDto> GetDashboardAsync();
    Task<ServiceResult> CreateUserAsync(UserContext admin, CreateAccountDto dto);
    Task<ServiceResult> CreateAgentAsync(UserContext admin, CreateAccountDto dto);
    Task<List<ApplicationUser>> GetUsersAsync();
    Task<List<ApplicationUser>> GetAgentsAsync();
}
