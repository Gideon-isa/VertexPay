using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Presentation.ApiResult;
using VertexPay.Common.Presentation.Context;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Wallets.Application.CloseWallet;
using Wolverine;

namespace VertexPay.Modules.Wallets.Presentation.CloseWallet;

internal sealed class CloseWalletEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("wallets/{walletId:Guid}/close", HandleAsync)
           .RequireAuthorization(Permission.CloseWallet.Code)
           .WithTags(Tags.Wallet)
           .WithName("CloseWallet")
           .WithSummary("Close a wallet")
           .WithDescription("Closes a user wallet");
    }


    private static async Task<IResult> HandleAsync(
        Guid walletId,
        [FromBody] CloseWalletRequest request,
        [FromServices] IMessageBus bus, 
        HttpContext httpContext)
    {
        if (request is null)
        {
            return Results.BadRequest("Request body is required");
        }
        Result<VertexExecutionContext> ctxResult = ExecutionContextFactory.BuildExecutionContext(httpContext.User);
        if (ctxResult.IsFailure)
        {
            return ApiResults.Problem(ctxResult);
        }

        Result<bool> result = await bus.InvokeAsync<Result<bool>>(
            new CloseWalletCommand(
                walletId, 
                request.ClosureReasonType, 
                request.ClosureReason, 
                request.Currency, 
                ctxResult.Value));
        
        return result.Match(Results.Ok, ApiResults.Problem);
    }
}
