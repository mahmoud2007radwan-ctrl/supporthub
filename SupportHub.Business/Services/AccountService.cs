using Microsoft.AspNetCore.Identity;
using SupportHub.Business.Common;
using SupportHub.Business.Interfaces;
using SupportHub.Data.Entities;
using SupportHub.Shared.Constants;

namespace SupportHub.Business.Services;

public class AccountService : IAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<ServiceResult<string>> LoginAsync(string email, string password, bool rememberMe)
    {
        // Same message for "unknown email" and "wrong password" so attackers cannot discover which emails exist.
        const string invalid = "Invalid email or password.";

        var user = await _userManager.FindByEmailAsync(email.Trim());
        if (user is null)
            return ServiceResult<string>.Fail(ServiceErrorType.Validation, invalid);

        var result = await _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: true);

        if (result.IsLockedOut)
            return ServiceResult<string>.Fail(ServiceErrorType.Validation,
                "Too many failed attempts. The account is locked for a few minutes.");

        if (!result.Succeeded)
            return ServiceResult<string>.Fail(ServiceErrorType.Validation, invalid);

        var roles = await _userManager.GetRolesAsync(user);
        var role = Roles.All.FirstOrDefault(roles.Contains) ?? string.Empty;
        return ServiceResult<string>.Ok(role);
    }

    public async Task LogoutAsync() => await _signInManager.SignOutAsync();
}
