using Microsoft.Extensions.DependencyInjection;

namespace OpsPilot.Application;

public static class AddApplicationDependencies
{

    // This method adds references to the application layer, such as services, repositories, and other dependencies.
    public static IServiceCollection AddApplicationReferences(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
             cfg.RegisterServicesFromAssembly(
                 typeof(AddApplicationDependencies).Assembly));

        return services;
    }

}
