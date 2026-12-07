using SupportHub.Shared.Enums;

namespace SupportHub.Shared.DTOs;

public record TicketInputDto(string Title, string Description, TicketPriority Priority, int? CategoryId);
