using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Domain.Enum;

namespace VertexPay.Modules.Payments.Application.Abstractions;

public interface IWebhookSignatureVerifier
{
    PaymentProvider Provider { get; }
    Result Verify(string rawPayload, string signatureHeader, string secret, CancellationToken cancelToken);
}
