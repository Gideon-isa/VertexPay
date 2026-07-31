using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Application.Models;
using VertexPay.Modules.Payments.Domain.Entities;
using VertexPay.Modules.Payments.Domain.Enum;

namespace VertexPay.Modules.Payments.Application.Abstractions;

/// <summary>
/// Per PRD §4.7's design rule applied to payment gateways too: no service outside
/// this module's Infrastructure layer may call Paystack/Flutterwave directly. The
/// Application layer only ever sees this interface.
/// </summary>
public interface IPaymentGatewayClient
{
    PaymentProvider Provider { get; }
    Task<Result<GatewaySessionResult>> InitializeSessionAsync(
        InitializePaymentRequest initializePayment, CancellationToken canclToken);

    Task<VerifyPaymentResult> VerifyAsync(Payment payment, CancellationToken cancelToken);
}
    
