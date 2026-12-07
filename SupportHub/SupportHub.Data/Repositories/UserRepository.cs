using Microsoft.EntityFrameworkCore;
using SupportHub.Data.Entities;

namespace SupportHub.Data.Repositories;

public class UserRepository : Repository<ApplicationUser, string>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    private IQueryable<ApplicationUser> UsersInRole(string roleName) =>
        from user in Context.Users
        join userRole in Context.UserRoles on user.Id equals userRole.UserId
        join role in Context.Roles on userRole.RoleId equals role.Id
        where role.Name == roleName
        select user;

    public async Task<List<ApplicationUser>> GetByRoleAsync(string roleName) =>
        await UsersInRole(roleName).AsNoTracking().OrderBy(u => u.FullName).ToListAsync();

    public async Task<int> CountByRoleAsync(string roleName) =>
        await UsersInRole(roleName).CountAsync();

    public async Task<bool> IsInRoleAsync(string userId, string roleName) =>
        await UsersInRole(roleName).AnyAsync(u => u.Id == userId);
}
