using System.Security.Claims;
using SupportHub.Shared.Constants;
using SupportHub.Shared.DTOs;

namespace SupportHub.Shared.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string? GetUserId(this ClaimsPrincipal principal) =>
        principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    public static UserContext ToUserContext(this ClaimsPrincipal principal)
    {
        var role = Roles.All.FirstOrDefault(principal.IsInRole) ?? string.Empty;
        return new UserContext(principal.GetUserId() ?? string.Empty, role);
    }
}
