using SupportHub.Data.Seed;

namespace SupportHub.Web.Services;

public class DatabaseSeedService : IHostedService
{
    private readonly IServiceProvider _services;
    private readonly SuperAdminSeedOptions _options;

    public DatabaseSeedService(IServiceProvider services, SuperAdminSeedOptions options)
    {
        _services = services;
        _options = options;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _services.CreateScope();
        await DbSeeder.SeedAsync(scope.ServiceProvider, _options);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
