using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Business.Interfaces;
using SupportHub.Shared.Constants;
using SupportHub.Api.Models;

namespace SupportHub.Api.Controllers;

[Authorize(Roles = Roles.SuperAdmin)]
[Route("api/superadmin")]
public class SuperAdminApiController : ApiBaseController
{
    private readonly ISuperAdminService _superAdmin;

    public SuperAdminApiController(ISuperAdminService superAdmin) => _superAdmin = superAdmin;

    [HttpGet("admins")]
    public async Task<ActionResult<List<UserResponse>>> Admins() =>
        (await _superAdmin.GetAdminsAsync()).Select(u => u.ToResponse()).ToList();

    [HttpPost("admins")]
    public async Task<IActionResult> CreateAdmin(CreateAccountRequest request)
    {
        var result = await _superAdmin.CreateAdminAsync(CurrentUser, request.ToDto());
        return result.Succeeded ? StatusCode(StatusCodes.Status201Created) : Fail(result);
    }
}
