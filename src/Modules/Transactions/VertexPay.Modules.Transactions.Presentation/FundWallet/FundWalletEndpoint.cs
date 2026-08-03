using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Messages.Payments;
using VertexPay.Common.Presentation.ApiResult;
using VertexPay.Common.Presentation.Context;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Transactions.Application.CreateTransaction;
using VertexPay.Modules.Transactions.Application.FundWallet;
using Wolverine;

namespace VertexPay.Modules.Transactions.Presentation.FundWallet;

internal sealed class FundWalletEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("wallet/fund", HandleAsync)
            .WithName("FundWallet")
            .WithSummary("Fund wallet")
            .WithDescription("Funds wallet account")
            .Produces<InitiatePaymentResult>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .WithTags(Tags.Transaction)
            .WithTags();
    }

    private static async Task<IResult> HandleAsync(
        [FromBody] FundWalletRequest request,
        [FromServices] IMessageBus bus,
        HttpContext httpContext,
        CancellationToken cancelToken)
    {
        Result<VertexExecutionContext> ctxResult = ExecutionContextFactory.BuildExecutionContext(httpContext.User);
        if (ctxResult.IsFailure)
        {
            return ApiResults.Problem(ctxResult);
        }

        Result<Guid> paymentResult = await bus.InvokeAsync<Result<Guid>>(new FundWalletCommand(
            ctxResult.Value, 
            request.Amount, 
            request.Currency, 
            request.IdempotencyKeyVale, 
            request.Provider,
            request.CustomerReference,
            request.CustomerEmail),
            cancellation: cancelToken);

        return paymentResult.Match(Results.Ok, ApiResults.Problem);
    }
}
