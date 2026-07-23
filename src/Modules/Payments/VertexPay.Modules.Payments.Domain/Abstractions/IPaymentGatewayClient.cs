using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Payments.Domain.Enum;

namespace VertexPay.Modules.Payments.Domain.Abstractions;

/// <summary>
/// Per PRD §4.7's design rule applied to payment gateways too: no service outside
/// this module's Infrastructure layer may call Paystack/Flutterwave directly. The
/// Application layer only ever sees this interface.
/// </summary>
public interface IPaymentGatewayClient
{
    Task<Result<GatewaySessionResult>> InitializeSessionAsync(PaymentProvider provider, Money money, string customerReference, CancellationToken canclToken);
}

public interface IWebhookSignatureVerifier
{
    Task<Result> VerifySignatureAsync(PaymentProvider provider, string payload, string signature, string secret, CancellationToken cancelToken);
}
