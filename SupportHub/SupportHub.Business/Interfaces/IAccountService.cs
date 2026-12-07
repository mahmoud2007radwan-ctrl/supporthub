using SupportHub.Business.Common;

namespace SupportHub.Business.Interfaces;

public interface IAccountService
{
    Task<ServiceResult<string>> LoginAsync(string email, string password, bool rememberMe);
    Task LogoutAsync();
}
