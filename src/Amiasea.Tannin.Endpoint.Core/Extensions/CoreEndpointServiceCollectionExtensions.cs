using Microsoft.Extensions.DependencyInjection;
using Amiasea.Tannin.Operation.Core;
using Microsoft.Extensions.Configuration;

namespace Amiasea.Tannin.Endpoint.Core;

public static class CoreEndpointServiceCollectionExtensions
{
    public static IServiceCollection AddCoreEndpoints(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCoreOperations(configuration);

        services
            .AddGraphQLServer("Core")
            .AddCoreTypes();

        return services;
    }
}