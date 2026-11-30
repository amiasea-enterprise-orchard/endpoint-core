using Microsoft.Extensions.Configuration;
using Amiasea.Tannin.Contract.Common.Endpoints;
using Amiasea.Tannin.Operation.Core;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace Amiasea.Tannin.Endpoint.Core;

public sealed class CoreWolverineExtension : IWolverineExtension
{
    public void Configure(WolverineOptions options)
    {

        options.Services.AddCoreOperations();

        options.Services
            .AddGraphQLServer("Core")
            .AddCoreTypes();

        options.Services.AddSingleton<IEndpointModule, CoreEndpointModule>();
    }
}