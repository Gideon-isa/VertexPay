using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Quartz.Impl.AdoJobStore.Common;
using VertexPay.Common.Domain;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Payments.Application.Abstractions;
using VertexPay.Modules.Payments.Domain.Enum;
using Wolverine;

namespace VertexPay.Modules.Payments.Presentation;

internal sealed class PaystackWebhookEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("webhooks/paystack", HandleAsync)
           .AllowAnonymous()
           .ExcludeFromDescription(); 
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
    private static async Task<IResult> HandleAsync(
        HttpRequest request, 
        [FromServices] IWebhookSignatureVerifierResolver resolver,
        [FromServices] IMessageBus messageBus,
        [FromServices] IConfiguration config, CancellationToken cancelToken)
    {
        using var reader = new StreamReader(request.Body);
        string rawPayload = await reader.ReadToEndAsync(cancelToken);

        string signature = request.Headers["x-paystack-signature"].ToString();  // header name also varies per provider — see note below
        string secret = config[$"Payments:paystack:WebhookSecret"]!;

        Result<IWebhookSignatureVerifier> verifierResult = resolver.Resolve(PaymentProvider.Paystack);
        if (verifierResult.IsFailure)
        {
            return Results.NotFound();
        }

        Result verifyResult = verifierResult.Value.Verify(rawPayload, signature, secret, cancelToken);
        if (verifyResult.IsFailure)
        {
            return Results.Unauthorized();
        }

        // ... rest of the dispatch logic, same as before ...
        //Result result = parsed.EventType switch
        //{
        //    "charge.success" => await _confirmHandler.Handle(
        //        new ConfirmPaymentFromWebhookCommand(parsed.Reference, parsed.Amount, parsed.Currency, webhookPayloadHash), ct),
        //    "charge.failed" => await _failHandler.Handle(
        //        new FailPaymentFromWebhookCommand(parsed.Reference, parsed.FailureReason, webhookPayloadHash), ct),
        //    "charge.reversed" => await _reverseHandler.Handle(
        //        new ReversePaymentFromWebhookCommand(parsed.Reference, webhookPayloadHash), ct),
        //    _ => Result.Success() // unrecognized event types: acknowledge, don't error
        //};

        return Results.Ok();
    }
}
