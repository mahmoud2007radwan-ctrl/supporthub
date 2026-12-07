using SupportHub.Data.Entities;

namespace SupportHub.Data.Repositories;

public interface IUserRepository : IRepository<ApplicationUser, string>
{
    Task<List<ApplicationUser>> GetByRoleAsync(string roleName);
    Task<int> CountByRoleAsync(string roleName);
    Task<bool> IsInRoleAsync(string userId, string roleName);
}
