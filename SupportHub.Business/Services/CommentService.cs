using SupportHub.Business.Common;
using SupportHub.Business.Interfaces;
using SupportHub.Business.Rules;
using SupportHub.Data.Entities;
using SupportHub.Data.Repositories;
using SupportHub.Shared.Constants;
using SupportHub.Shared.DTOs;
using SupportHub.Shared.Enums;

namespace SupportHub.Business.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _comments;
    private readonly ITicketRepository _tickets;

    public CommentService(ICommentRepository comments, ITicketRepository tickets)
    {
        _comments = comments;
        _tickets = tickets;
    }

    public async Task<ServiceResult<List<Comment>>> GetForTicketAsync(UserContext user, int ticketId)
    {
        var ticket = await _tickets.GetByIdAsync(ticketId);
        if (ticket is null)
            return ServiceResult<List<Comment>>.Fail(ServiceErrorType.NotFound, "Ticket not found.");

        // Same visibility as the ticket itself: Admin = all, User = own, SupportAgent = assigned.
        if (!TicketPermissions.CanView(user, ticket))
            return ServiceResult<List<Comment>>.Fail(ServiceErrorType.Forbidden, "You do not have access to this ticket.");

        return ServiceResult<List<Comment>>.Ok(await _comments.GetByTicketAsync(ticketId));
    }

    public async Task<ServiceResult> AddAsync(UserContext user, int ticketId, string content)
    {
        var ticket = await _tickets.GetByIdAsync(ticketId);
        if (ticket is null)
            return ServiceResult.Fail(ServiceErrorType.NotFound, "Ticket not found.");

        // Admins can read comments but not write them. Users/agents only on their own/assigned tickets.
        if (!TicketPermissions.GetActions(user, ticket).CanComment)
        {
            if (TicketPermissions.CanView(user, ticket) && ticket.Status == TicketStatus.Closed
                && user.Role != Roles.Admin)
                return ServiceResult.Fail(ServiceErrorType.Conflict, "Comments are closed on a Closed ticket.");

            return ServiceResult.Fail(ServiceErrorType.Forbidden, "You are not allowed to comment on this ticket.");
        }

        var text = content?.Trim() ?? string.Empty;
        if (text.Length == 0)
            return ServiceResult.Fail(ServiceErrorType.Validation, "Comment cannot be empty.");
        if (text.Length > 2000)
            return ServiceResult.Fail(ServiceErrorType.Validation, "Comment must be at most 2000 characters.");

        await _comments.AddAsync(new Comment
        {
            TicketId = ticketId,
            UserId = user.UserId,       // always the logged-in user
            Content = text,
            CreatedAt = DateTime.UtcNow
        });
        await _comments.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<int>> DeleteAsync(UserContext user, int commentId)
    {
        var comment = await _comments.GetWithTicketAsync(commentId);
        if (comment is null)
            return ServiceResult<int>.Fail(ServiceErrorType.NotFound, "Comment not found.");

        var ticket = comment.Ticket;
        var isAdmin = user.Role == Roles.Admin;
        var isAuthor = comment.UserId == user.UserId
                       && TicketPermissions.CanView(user, ticket)
                       && ticket.Status != TicketStatus.Closed;

        if (!isAdmin && !isAuthor)
            return ServiceResult<int>.Fail(ServiceErrorType.Forbidden, "You are not allowed to delete this comment.");

        _comments.Remove(comment); // only the comment; the ticket stays
        await _comments.SaveChangesAsync();
        return ServiceResult<int>.Ok(ticket.Id);
    }
}
