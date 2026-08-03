using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Presentation.ApiResult;
using VertexPay.Common.Presentation.Context;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Transactions.Application.PurchaseAirtime;
using VertexPay.Modules.Transactions.Domain.Enum;
using Wolverine;

namespace VertexPay.Modules.Transactions.Presentation.PurchaseElectricity;

internal sealed class PurchaseElectricityEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("utilities/electricity", HandleAsync)
            .RequireAuthorization(Permission.MakeTransaction.Code)
            .WithTags(Tags.Transaction)
            .WithName("PurchaseElectricity")
            .WithSummary("Purchase electricity token");
            
    }

    private async static Task<IResult> HandleAsync(
        [FromBody] PurchaseElectricityRequest request,
        [FromServices] IMessageBus bus,
        HttpContext httpContext,
        CancellationToken cancelToken)
    {
        Result<VertexExecutionContext> ctxResult = ExecutionContextFactory.BuildExecutionContext(httpContext.User);
        if (ctxResult.IsFailure)
        {
           return ApiResults.Problem(ctxResult);
        }

        Result result = await bus.InvokeAsync<Result>(
            new PurchaseAirtimeCommand(
                ctxResult.Value,
                request.Amount,
                request.Currency,
                request.IdempotencyKey,
                request.ProviderId,
                request.MeterNumber),
            cancelToken);

        return result.Match(Results.NoContent, ApiResults.Problem);
    }
}
