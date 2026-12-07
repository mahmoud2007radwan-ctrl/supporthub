using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Business.Interfaces;
using SupportHub.Shared.Constants;
using SupportHub.Api.Models;

namespace SupportHub.Api.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("api/admin")]
public class AdminApiController : ApiBaseController
{
    private readonly IAdminService _admin;

    public AdminApiController(IAdminService admin) => _admin = admin;

    [HttpGet("users")]
    public async Task<ActionResult<List<UserResponse>>> Users() =>
        (await _admin.GetUsersAsync()).Select(u => u.ToResponse()).ToList();

    /// <summary>The Id returned here is what you send to POST /api/tickets/{id}/assign.</summary>
    [HttpGet("agents")]
    public async Task<ActionResult<List<UserResponse>>> Agents() =>
        (await _admin.GetAgentsAsync()).Select(u => u.ToResponse()).ToList();

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser(CreateAccountRequest request)
    {
        var result = await _admin.CreateUserAsync(CurrentUser, request.ToDto());
        return result.Succeeded ? StatusCode(StatusCodes.Status201Created) : Fail(result);
    }

    [HttpPost("agents")]
    public async Task<IActionResult> CreateAgent(CreateAccountRequest request)
    {
        var result = await _admin.CreateAgentAsync(CurrentUser, request.ToDto());
        return result.Succeeded ? StatusCode(StatusCodes.Status201Created) : Fail(result);
    }
}
