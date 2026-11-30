using Amiasea.Tannin.Contract.Common.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Amiasea.Tannin.Endpoint.Core;

public sealed class CoreEndpointModule : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGraphQL(schemaName: "Core");
    }
}