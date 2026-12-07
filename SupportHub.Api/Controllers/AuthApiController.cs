using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Business.Interfaces;
using SupportHub.Api.Models;
using SupportHub.Api.Services;

namespace SupportHub.Api.Controllers;

[Route("api/auth")]
public class AuthApiController : ApiBaseController
{
    private readonly IAccountService _accounts;
    private readonly IJwtTokenService _tokens;

    public AuthApiController(IAccountService accounts, IJwtTokenService tokens)
    {
        _accounts = accounts;
        _tokens = tokens;
    }

    /// <summary>Exchange email + password for a JWT. Send it as "Authorization: Bearer &lt;token&gt;".</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var result = await _accounts.ValidateCredentialsAsync(request.Email, request.Password);
        if (!result.Succeeded) return Fail(result);

        var user = result.Value!;
        var (token, expires) = _tokens.Create(user);
        return new LoginResponse(token, expires, user.UserId, user.Email, user.FullName, user.Role);
    }

    /// <summary>Who am I? Useful to test that the token works.</summary>
    [HttpGet("me")]
    public ActionResult<MeResponse> Me() => new MeResponse(
        CurrentUser.UserId,
        User.FindFirst(ClaimTypes.Email)?.Value,
        User.FindFirst(ClaimTypes.Name)?.Value,
        CurrentUser.Role);
}
