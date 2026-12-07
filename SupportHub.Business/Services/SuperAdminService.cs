using SupportHub.Business.Common;
using SupportHub.Business.Interfaces;
using SupportHub.Data.Entities;
using SupportHub.Shared.Constants;
using SupportHub.Shared.DTOs;

namespace SupportHub.Business.Services;

public class SuperAdminService : ISuperAdminService
{
    private readonly IUserService _userService;

    public SuperAdminService(IUserService userService) => _userService = userService;

    public Task<ServiceResult> CreateAdminAsync(UserContext superAdmin, CreateAccountDto dto) =>
        _userService.CreateAccountAsync(superAdmin, dto, Roles.Admin);

    public Task<List<ApplicationUser>> GetAdminsAsync() => _userService.GetByRoleAsync(Roles.Admin);
}
