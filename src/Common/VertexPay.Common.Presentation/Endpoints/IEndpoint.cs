using Microsoft.AspNetCore.Routing;

namespace VertexPay.Common.Presentation.Endpoints;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
