using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Business.Common;
using SupportHub.Shared.DTOs;
using SupportHub.Shared.Extensions;

namespace SupportHub.Api.Controllers;

/// <summary>
/// Base for all API controllers. Everything requires a valid JWT unless an action says [AllowAnonymous].
/// Turns failed ServiceResults into proper HTTP status codes.
/// </summary>
[ApiController]
[Authorize]
public abstract class ApiBaseController : ControllerBase
{
    protected UserContext CurrentUser => User.ToUserContext();

    protected ObjectResult Fail(ServiceResult result)
    {
        var (status, title) = result.ErrorType switch
        {
            ServiceErrorType.NotFound => (StatusCodes.Status404NotFound, "Not found"),
            ServiceErrorType.Forbidden => (StatusCodes.Status403Forbidden, "Forbidden"),
            ServiceErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            ServiceErrorType.Unauthorized => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            _ => (StatusCodes.Status400BadRequest, "Bad request")
        };

        return Problem(detail: string.Join(" ", result.Errors), title: title, statusCode: status);
    }
}
