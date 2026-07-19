using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Presentation.ApiResult;
using VertexPay.Common.Presentation.Context;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Wallets.Application.GetWallet;
using Wolverine;

namespace VertexPay.Modules.Wallets.Presentation.GetWallets;

internal sealed class GetWalletsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("wallets/", async (IMessageBus bus, HttpContext httpContext) =>
        {
            Result<VertexExecutionContext> ctxResult = ExecutionContextFactory.BuildExecutionContext(httpContext.User);
            if (ctxResult.IsFailure)
            {
                return ApiResults.Problem(ctxResult);
            }

            Result<List<WalletResponse>> result = await bus.InvokeAsync<Result<List<WalletResponse>>>(new GetWalletsQuery(ctxResult.Value));
            return result.Match(Results.Ok, ApiResults.Problem);

        }).AllowAnonymous()
           .WithTags(Tags.Wallet)
           .WithName("GetWallets")
           .WithSummary("Get all wallet")
           .WithDescription("Retrieves all wallet");
        
    }
}
