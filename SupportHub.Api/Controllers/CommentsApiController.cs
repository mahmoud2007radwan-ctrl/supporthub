using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Business.Interfaces;
using SupportHub.Shared.Constants;
using SupportHub.Api.Models;

namespace SupportHub.Api.Controllers;

[Authorize(Roles = Roles.TicketUsers)]
public class CommentsApiController : ApiBaseController
{
    private readonly ICommentService _comments;

    public CommentsApiController(ICommentService comments) => _comments = comments;

    [HttpGet("api/tickets/{ticketId:int}/comments")]
    public async Task<ActionResult<List<CommentResponse>>> List(int ticketId)
    {
        var result = await _comments.GetForTicketAsync(CurrentUser, ticketId);
        if (!result.Succeeded) return Fail(result);

        return result.Value!.Select(c => c.ToResponse()).ToList();
    }

    [HttpPost("api/tickets/{ticketId:int}/comments")]
    public async Task<IActionResult> Add(int ticketId, CommentRequest request)
    {
        var result = await _comments.AddAsync(CurrentUser, ticketId, request.Content);
        return result.Succeeded ? Created($"/api/tickets/{ticketId}/comments", null) : Fail(result);
    }

    [HttpDelete("api/comments/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _comments.DeleteAsync(CurrentUser, id);
        return result.Succeeded ? NoContent() : Fail(result);
    }
}
