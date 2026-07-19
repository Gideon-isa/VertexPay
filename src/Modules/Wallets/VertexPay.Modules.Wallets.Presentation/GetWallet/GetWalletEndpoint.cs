using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Presentation.ApiResult;
using VertexPay.Common.Presentation.Context;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Wallets.Application.GetWallet;
using Wolverine;

namespace VertexPay.Modules.Wallets.Presentation.GetWallet;

internal sealed class GetWalletEndpoint : IEndpoint
{
   
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("wallets/{id:Guid}", HandleAsync)
           .AllowAnonymous()
           .WithTags(Tags.Wallet)
           .WithName("GetWallet")
           .WithSummary("Close a wallet")
           .WithDescription("Closes a user wallet");
    }

    private static async Task<IResult> HandleAsync([FromRoute] Guid id, [FromServices] IMessageBus bus, HttpContext httpContext)
    {
        Result<VertexExecutionContext> ctxResult = ExecutionContextFactory.BuildExecutionContext(httpContext.User);
        if (ctxResult.IsFailure)
        {
            return ApiResults.Problem(ctxResult);
        }

        Result<WalletResponse> result = await bus.InvokeAsync<Result<WalletResponse>>(new GetWalletQuery(id, ctxResult.Value));
        return result.Match(Results.Ok, ApiResults.Problem);
    }
}
