using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Infrastructure.BackgroundJobs;
using MechanicShop.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Testcontainers.MsSql;
using Xunit;

namespace MechanicShop.Api.IntegrationTests.Common;

public class WebAppFactory : WebApplicationFactory<IAssemblyMarker>, IAsyncLifetime
{
    // ===============================================================================================
    // DATABASE SWITCH (Local SSMS vs Docker):
    // Set to true  -> Uses Local SQLEXPRESS / SSMS (Fast, zero Docker RAM, uses local database)
    // Set to false -> Uses Docker Testcontainers (Default for CI/CD environments)
    // ===============================================================================================
    public const bool UseLocalSqlServer = false;

    private const string LocalDbConnectionString =
        "Server=.\\SQLEXPRESS;Database=MechanicShop_IntegrationTests;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;";

    private readonly MsSqlContainer? _dbContainer = UseLocalSqlServer
        ? null
        : new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public AppHttpClient CreateAppHttpClient()
    {
        return new AppHttpClient(CreateClient());
    }

    public IMediator CreateMediator()
    {
        var serviceScope = Services.CreateScope();

        return serviceScope.ServiceProvider.GetRequiredService<IMediator>();
    }

    public IAppDbContext CreateAppDbContext()
    {
        var serviceScope = Services.CreateScope();

        return serviceScope.ServiceProvider.GetRequiredService<IAppDbContext>();
    }

    public async ValueTask InitializeAsync()
    {
        if (!UseLocalSqlServer && _dbContainer is not null)
        {
            await _dbContainer.StartAsync();
        }

        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        context.WorkOrders.RemoveRange(context.WorkOrders);
        await context.SaveChangesAsync();
    }

    public new async Task DisposeAsync()
    {
        if (!UseLocalSqlServer && _dbContainer is not null)
        {
            await _dbContainer.StopAsync();
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IHostedService>();
            services.RemoveAll<OverdueBookingCleanupService>();

            services.RemoveAll<DbContextOptions<AppDbContext>>();

            var connectionString = UseLocalSqlServer
                ? LocalDbConnectionString
                : _dbContainer!.GetConnectionString();

            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
                options.UseSqlServer(connectionString);
            });
        });
    }
}