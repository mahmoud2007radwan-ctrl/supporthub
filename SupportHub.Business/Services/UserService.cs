using Microsoft.AspNetCore.Identity;
using SupportHub.Business.Common;
using SupportHub.Business.Interfaces;
using SupportHub.Data.Entities;
using SupportHub.Data.Repositories;
using SupportHub.Shared.Constants;
using SupportHub.Shared.DTOs;

namespace SupportHub.Business.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserRepository _users;

    public UserService(UserManager<ApplicationUser> userManager, IUserRepository users)
    {
        _userManager = userManager;
        _users = users;
    }

    private static bool MayCreate(string creatorRole, string targetRole) => creatorRole switch
    {
        Roles.SuperAdmin => targetRole == Roles.Admin,
        Roles.Admin => targetRole is Roles.User or Roles.SupportAgent,
        _ => false
    };

    public async Task<ServiceResult> CreateAccountAsync(UserContext creator, CreateAccountDto dto, string targetRole)
    {
        if (!MayCreate(creator.Role, targetRole))
            return ServiceResult.Fail(ServiceErrorType.Forbidden, "You are not allowed to create this type of account.");

        var email = dto.Email.Trim();
        var fullName = dto.FullName.Trim();

        if (fullName.Length == 0 || email.Length == 0)
            return ServiceResult.Fail(ServiceErrorType.Validation, "Full name and email are required.");

        if (await _userManager.FindByEmailAsync(email) is not null)
            return ServiceResult.Fail(ServiceErrorType.Validation, "An account with this email already exists.");

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true 
        };

        var create = await _userManager.CreateAsync(user, dto.Password);
        if (!create.Succeeded)
            return ServiceResult.Fail(ServiceErrorType.Validation, create.Errors.Select(e => e.Description).ToArray());

        var addRole = await _userManager.AddToRoleAsync(user, targetRole);
        if (!addRole.Succeeded)
        {
            await _userManager.DeleteAsync(user); 
            return ServiceResult.Fail(ServiceErrorType.Validation, "The account could not be created. Please try again.");
        }

        return ServiceResult.Ok();
    }

    public Task<List<ApplicationUser>> GetByRoleAsync(string role) => _users.GetByRoleAsync(role);

    public Task<int> CountByRoleAsync(string role) => _users.CountByRoleAsync(role);
}
