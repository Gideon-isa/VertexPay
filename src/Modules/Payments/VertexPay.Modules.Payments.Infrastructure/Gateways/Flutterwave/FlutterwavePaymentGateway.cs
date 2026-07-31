using Microsoft.Extensions.Options;
using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Application.Abstractions;
using VertexPay.Modules.Payments.Application.Models;
using VertexPay.Modules.Payments.Application.Models.Flutterwave;
using VertexPay.Modules.Payments.Domain.Entities;
using VertexPay.Modules.Payments.Domain.Enum;

namespace VertexPay.Modules.Payments.Infrastructure.Gateways.Flutterwave;

public sealed class FlutterwavePaymentGateway(
    FlutterwaveHttpClient flutterwaveHttpClient, 
    IOptions<FlutterwaveOptions> options) : IPaymentGatewayClient
{
    public PaymentProvider Provider => PaymentProvider.Flutterwave;

    public async Task<Result<GatewaySessionResult>> InitializeSessionAsync(InitializePaymentRequest initializePayment, CancellationToken canclToken)
    {
        var flutterwaveRequest = new FlutterwaveInitializeRequest
        {
            TxRef = initializePayment.Reference,
            Amount = initializePayment.Amount,
            Currency = initializePayment.Currency.ToString().ToUpperInvariant(),
            RedirectUrl = options.Value.RedirectUrl,
            Customer = new Customer
            {
                Name = initializePayment.CustomerName,
                Email = initializePayment.Email
            },
            Customizations = new Customizations
            {
                Title = "Vertex Wallet Funding",
                Description = "Wallet Top Up"
            }
        };
        FlutterwaveInitializeResponse response = await flutterwaveHttpClient.InitializePaymentAsync(flutterwaveRequest, canclToken);
        return new GatewaySessionResult(initializePayment.Reference, new Uri(response.Data.Link));
    }

    public Task<VerifyPaymentResult> VerifyAsync(Payment payment, CancellationToken cancelToken)
    {
        throw new NotImplementedException();
    }
}
