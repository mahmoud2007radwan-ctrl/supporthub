using SupportHub.Business.Common;
using SupportHub.Shared.DTOs;

namespace SupportHub.Business.Interfaces;

public interface IAccountService
{
    Task<ServiceResult<string>> LoginAsync(string email, string password, bool rememberMe);
    Task LogoutAsync();

    /// <summary>Checks email + password without signing in (no cookie). Used by the API to issue a JWT.</summary>
    Task<ServiceResult<AuthenticatedUserDto>> ValidateCredentialsAsync(string email, string password);
}
