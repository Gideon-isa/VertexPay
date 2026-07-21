using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Presentation.ApiResult;
using VertexPay.Common.Presentation.Context;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Wallets.Application.FreezeWallet;
using VertexPay.Modules.Wallets.Application.GetWallet;
using Wolverine;

namespace VertexPay.Modules.Wallets.Presentation.FreezeWallet;

internal sealed class FreezeWalletEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("wallet/{id:Guid}/freeze", HandleAsync)
            .RequireAuthorization(Permission.FreezeWallet.Code)
            .WithTags(Tags.Wallet)
            .WithName("Freeze")
            .WithSummary("Freeze wallet")
            .WithDescription("Freeze user's wallet");
    }

    private static async Task<IResult> HandleAsync([FromRoute] Guid id, [FromBody] FreezeWalletRequest request, IMessageBus bus, HttpContext httpContext)
    {

        Result<VertexExecutionContext> ctxResult
        = ExecutionContextFactory.BuildExecutionContext(httpContext.User);

        if (ctxResult.IsFailure)
        {
            return ApiResults.Problem(ctxResult);
        }

        Result<WalletResponse> result
            = await bus.InvokeAsync<Result<WalletResponse>>(new FreezeWalletCommand(id, request.FreezeReason, request.Details, ctxResult.Value));

        return result.Match(Results.Ok, ApiResults.Problem);
    }
}
