using SupportHub.Data.Entities;
using SupportHub.Shared.DTOs;
using SupportHub.Shared.Enums;

namespace SupportHub.Api.Models;

// The API never returns EF entities directly: they contain circular references and fields clients must not see.

public record LoginResponse(string Token, DateTime ExpiresAtUtc, string UserId, string Email, string FullName, string Role);

public record MeResponse(string UserId, string? Email, string? FullName, string Role);

public record UserResponse(string Id, string FullName, string? Email);

public record CategoryResponse(int Id, string Name);

public record TicketSummaryResponse(
    int Id, string Title, TicketPriority Priority, TicketStatus Status,
    string? Category, string CreatedBy, string? AssignedAgent, DateTime CreatedAtUtc);

public record TicketDetailsResponse(
    int Id, string Title, string Description, TicketPriority Priority, TicketStatus Status,
    int? CategoryId, string? Category, string CreatedBy, string? AssignedAgent,
    DateTime CreatedAtUtc, TicketActions Actions);

public record CommentResponse(int Id, string Content, DateTime CreatedAtUtc, string Author);

public static class ApiMappings
{
    // EF returns DateTime with Kind=Unspecified; mark it as UTC so JSON gets the "Z" suffix.
    private static DateTime Utc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);

    public static TicketSummaryResponse ToSummary(this Ticket t) => new(
        t.Id, t.Title, t.Priority, t.Status, t.Category?.Name,
        t.CreatedByUser.FullName, t.AssignedAgent?.FullName, Utc(t.CreatedAt));

    public static TicketDetailsResponse ToDetails(this Ticket t, TicketActions actions) => new(
        t.Id, t.Title, t.Description, t.Priority, t.Status, t.CategoryId, t.Category?.Name,
        t.CreatedByUser.FullName, t.AssignedAgent?.FullName, Utc(t.CreatedAt), actions);

    public static CommentResponse ToResponse(this Comment c) =>
        new(c.Id, c.Content, Utc(c.CreatedAt), c.User.FullName);

    public static UserResponse ToResponse(this ApplicationUser u) => new(u.Id, u.FullName, u.Email);

    public static CategoryResponse ToResponse(this Category c) => new(c.Id, c.Name);
}
