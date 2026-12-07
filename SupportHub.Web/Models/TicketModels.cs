using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using SupportHub.Data.Entities;
using SupportHub.Shared.DTOs;
using SupportHub.Shared.Enums;

namespace SupportHub.Web.Models;

public abstract class TicketFormModel
{
    [Required, StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;

    [Display(Name = "Category")]
    public int? CategoryId { get; set; }

    [BindNever, ValidateNever]
    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();

    public TicketInputDto ToDto() => new(Title, Description, Priority, CategoryId);
}

public class TicketCreateModel : TicketFormModel { }

public class TicketEditModel : TicketFormModel { }

public class AssignAgentModel
{
    [Required(ErrorMessage = "Please select a support agent.")]
    [Display(Name = "Support agent")]
    public string? AgentId { get; set; }

    [BindNever, ValidateNever]
    public IEnumerable<SelectListItem> Agents { get; set; } = Enumerable.Empty<SelectListItem>();

    [BindNever, ValidateNever]
    public Ticket? Ticket { get; set; }
}

public class CommentCreateModel
{
    [Required(ErrorMessage = "Please write a comment."), StringLength(2000)]
    public string Content { get; set; } = string.Empty;
}

public class TicketIndexViewModel
{
    public List<Ticket> Tickets { get; set; } = new();
    public TicketStatus? Status { get; set; }
}

public class TicketDetailsViewModel
{
    public Ticket Ticket { get; set; } = null!;
    public TicketActions Actions { get; set; } = null!;
    public List<Comment> Comments { get; set; } = new();
    public CommentCreateModel NewComment { get; set; } = new();
}
