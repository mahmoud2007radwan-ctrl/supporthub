using SupportHub.Business.Common;
using SupportHub.Data.Entities;
using SupportHub.Shared.DTOs;

namespace SupportHub.Business.Interfaces;

public interface IUserService
{
    Task<ServiceResult> CreateAccountAsync(UserContext creator, CreateAccountDto dto, string targetRole);
    Task<List<ApplicationUser>> GetByRoleAsync(string role);
    Task<int> CountByRoleAsync(string role);
}
