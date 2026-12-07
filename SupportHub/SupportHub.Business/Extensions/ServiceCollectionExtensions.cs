using Microsoft.Extensions.DependencyInjection;
using SupportHub.Business.Interfaces;
using SupportHub.Business.Services;

namespace SupportHub.Business.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<ISuperAdminService, SuperAdminService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<ICommentService, CommentService>();
        return services;
    }
}
