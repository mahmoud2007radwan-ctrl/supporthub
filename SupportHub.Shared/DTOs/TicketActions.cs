namespace SupportHub.Shared.DTOs;

public record TicketActions(
    bool CanEdit,
    bool CanAssign,
    bool CanStartWork,
    bool CanResolve,
    bool CanClose,
    bool CanDelete,
    bool CanComment);
