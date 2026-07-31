using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Application.Abstractions;
using VertexPay.Modules.Payments.Domain.Enum;

namespace VertexPay.Modules.Payments.Infrastructure.Security;

internal sealed class FlutterwaveSignatureVerifier : IWebhookSignatureVerifier
{
    public PaymentProvider Provider => PaymentProvider.Paystack;

    public Result Verify(string rawPayload, string signatureHeader, string secret, CancellationToken cancelToken)
    {
        throw new NotImplementedException();
    }
}
