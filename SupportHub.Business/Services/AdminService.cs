using SupportHub.Business.Common;
using SupportHub.Business.Interfaces;
using SupportHub.Data.Entities;
using SupportHub.Data.Repositories;
using SupportHub.Shared.Constants;
using SupportHub.Shared.DTOs;
using SupportHub.Shared.Enums;

namespace SupportHub.Business.Services;

public class AdminService : IAdminService
{
    private readonly IUserService _userService;
    private readonly ITicketRepository _tickets;

    public AdminService(IUserService userService, ITicketRepository tickets)
    {
        _userService = userService;
        _tickets = tickets;
    }

    public async Task<AdminDashboardDto> GetDashboardAsync()
    {
        // Awaited one by one: a scoped DbContext must not run two queries at the same time.
        var total = await _tickets.CountAsync();
        var open = await _tickets.CountAsync(t => t.Status == TicketStatus.Open);
        var assigned = await _tickets.CountAsync(t => t.Status == TicketStatus.Assigned);
        var inProgress = await _tickets.CountAsync(t => t.Status == TicketStatus.InProgress);
        var resolved = await _tickets.CountAsync(t => t.Status == TicketStatus.Resolved);
        var closed = await _tickets.CountAsync(t => t.Status == TicketStatus.Closed);
        var users = await _userService.CountByRoleAsync(Roles.User);
        var agents = await _userService.CountByRoleAsync(Roles.SupportAgent);

        return new AdminDashboardDto(total, open, assigned, inProgress, resolved, closed, users, agents);
    }

    public Task<ServiceResult> CreateUserAsync(UserContext admin, CreateAccountDto dto) =>
        _userService.CreateAccountAsync(admin, dto, Roles.User);

    public Task<ServiceResult> CreateAgentAsync(UserContext admin, CreateAccountDto dto) =>
        _userService.CreateAccountAsync(admin, dto, Roles.SupportAgent);

    public Task<List<ApplicationUser>> GetUsersAsync() => _userService.GetByRoleAsync(Roles.User);

    public Task<List<ApplicationUser>> GetAgentsAsync() => _userService.GetByRoleAsync(Roles.SupportAgent);
}
