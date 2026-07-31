using Microsoft.Extensions.Options;
using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Application.Abstractions;
using VertexPay.Modules.Payments.Application.Models;
using VertexPay.Modules.Payments.Application.Models.Paystack;
using VertexPay.Modules.Payments.Domain.Entities;
using VertexPay.Modules.Payments.Domain.Enum;

namespace VertexPay.Modules.Payments.Infrastructure.Gateways.Paystack;

internal sealed class PaystackGatewayClient(PaystackHttpClient paystackHttpClient, IOptions<PaystackOptions> options) 
    : IPaymentGatewayClient
{
    public PaymentProvider Provider => PaymentProvider.Paystack;

    public async Task<Result<GatewaySessionResult>> InitializeSessionAsync(
        InitializePaymentRequest initializePayment, 
        CancellationToken canclToken)
    {
        var payload = new PaystackInitializeRequest
        {
            Email = initializePayment.Email,
            Amount = (long)initializePayment.Amount * 100,
            Currency = initializePayment.Currency.ToString().ToUpperInvariant(),
            Reference = initializePayment.Reference,
            CallbackUrl = options.Value.CallbackUrl,
        };

        PaystackInitilalizeResponse response = await paystackHttpClient.InitializeAsync(payload, canclToken);
        return new GatewaySessionResult(response.Data.Reference, new Uri(response.Data.AuthorizationUrl));
    }

    public async Task<VerifyPaymentResult> VerifyAsync(Payment payment, CancellationToken cancelToken)
    {
        PaystackVerifyResponse response = await paystackHttpClient.VerifyAsync(payment.ProviderReference, cancelToken);

        return new VerifyPaymentResult
        {
            IsSuccessful = response.Data.Status == "success",
            Amount = response.Data.Amount / 100m,
            Currency = response.Data.Currency,
            ProviderReference = response.Data.Reference,
            PaidAt = response.Data.PaidAt,
            Channel = response.Data.Channel,
        };
    }
}
