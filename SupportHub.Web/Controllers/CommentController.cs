using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportHub.Business.Interfaces;
using SupportHub.Shared.Constants;
using SupportHub.Web.Models;

namespace SupportHub.Web.Controllers;

[Authorize(Roles = Roles.TicketUsers)]
public class CommentController : AppController
{
    private readonly ICommentService _comments;

    public CommentController(ICommentService comments) => _comments = comments;

    [HttpPost]
    public async Task<IActionResult> Add(int ticketId, CommentCreateModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage
                                ?? "Invalid comment.";
            return RedirectToAction("Details", "Ticket", new { id = ticketId });
        }

        var result = await _comments.AddAsync(CurrentUser, ticketId, model.Content);
        if (!result.Succeeded) return Failure(result, "Details", new { controller = "Ticket", id = ticketId });

        TempData["Success"] = "Comment added.";
        return RedirectToAction("Details", "Ticket", new { id = ticketId });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _comments.DeleteAsync(CurrentUser, id);
        if (!result.Succeeded) return HardFailure(result) ?? Failure(result, "Index", new { controller = "Ticket" });

        TempData["Success"] = "Comment deleted.";
        return RedirectToAction("Details", "Ticket", new { id = result.Value });
    }
}
