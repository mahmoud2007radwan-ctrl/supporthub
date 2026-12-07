using System.ComponentModel.DataAnnotations;
using SupportHub.Shared.DTOs;
using SupportHub.Shared.Enums;

namespace SupportHub.Api.Models;

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

/// <summary>Create or update a ticket. Status, owner, agent and date are not accepted here on purpose.</summary>
public class TicketRequest
{
    [Required, StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public TicketPriority? Priority { get; set; }

    public int? CategoryId { get; set; }

    public TicketInputDto ToDto() => new(Title, Description, Priority!.Value, CategoryId);
}

public class AssignAgentRequest
{
    [Required]
    public string? AgentId { get; set; }
}

public class CommentRequest
{
    [Required, StringLength(2000)]
    public string Content { get; set; } = string.Empty;
}

public class CreateAccountRequest
{
    [Required, StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    public CreateAccountDto ToDto() => new(FullName, Email, Password);
}
