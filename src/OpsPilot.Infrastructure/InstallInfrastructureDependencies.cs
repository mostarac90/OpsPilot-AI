using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Infrastructure.Persistence;
using OpsPilot.Infrastructure.Persistence.Repositories;

namespace OpsPilot.Infrastructure;

public static class InstallInfrastructureDependencies
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // If ConnectionStrings:Postgres is set, use real PostgreSQL; otherwise use an in-memory database.
        var postgres = configuration.GetConnectionString("Postgres");

        services.AddDbContext<OpsPilotDbContext>(options =>
        {
            if (string.IsNullOrWhiteSpace(postgres))
            {
                options.UseInMemoryDatabase("OpsPilot");
            }
            else
            {
                options.UseNpgsql(postgres);
            }
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<OpsPilotDbContext>());
        services.AddScoped<IIncidentRepository, IncidentRepository>();

        return services;
    }
}
