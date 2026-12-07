using System.ComponentModel.DataAnnotations;
using SupportHub.Shared.Enums;

namespace SupportHub.Data.Entities;

public class Ticket
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public TicketStatus Status { get; set; } = TicketStatus.Open;

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string CreatedByUserId { get; set; } = string.Empty;
    public ApplicationUser CreatedByUser { get; set; } = null!;

    public string? AssignedAgentId { get; set; }
    public ApplicationUser? AssignedAgent { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
