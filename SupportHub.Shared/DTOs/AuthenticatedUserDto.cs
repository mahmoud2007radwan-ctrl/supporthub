namespace SupportHub.Shared.DTOs;

/// <summary>A user whose credentials were verified (used to issue an API token).</summary>
public record AuthenticatedUserDto(string UserId, string Email, string FullName, string Role);
