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
using VertexPay.Modules.Wallets.Application.UnfreezeWallet;
using Wolverine;

namespace VertexPay.Modules.Wallets.Presentation.UnFreezeWallet;

internal sealed class UnFreezeWalletEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("wallet/{id:Guid}/unfreeze", HandleAsync)
           .RequireAuthorization(Permission.UnfreezeWallet.Code)
           .WithTags(Tags.Wallet)
           .WithName("UnFreeze")
           .WithSummary("UnFreeze wallet")
           .WithDescription("UnFreezes user's wallet");
    }


    private static async Task<IResult> HandleAsync([FromRoute] Guid id, IMessageBus bus, HttpContext httpContext)
    {

        Result<VertexExecutionContext> ctxResult
        = ExecutionContextFactory.BuildExecutionContext(httpContext.User);

        if (ctxResult.IsFailure)
        {
            return ApiResults.Problem(ctxResult);
        }

        Result<WalletResponse> result
            = await bus.InvokeAsync<Result<WalletResponse>>(new UnfreezeWalletCommand(id, ctxResult.Value));

        return result.Match(Results.Ok, ApiResults.Problem);
    }
}
