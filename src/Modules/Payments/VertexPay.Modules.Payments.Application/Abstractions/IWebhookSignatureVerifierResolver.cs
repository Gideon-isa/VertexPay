using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Domain.Enum;

namespace VertexPay.Modules.Payments.Application.Abstractions;

public interface IWebhookSignatureVerifierResolver
{
    Result<IWebhookSignatureVerifier> Resolve(PaymentProvider provider);
}
