using System.Reflection.Metadata;
using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Application.Abstractions;
using VertexPay.Modules.Payments.Domain.Enum;
using VertexPay.Modules.Payments.Domain.Errors;

namespace VertexPay.Modules.Payments.Infrastructure.Security;

internal sealed class PaystackSignatureVerifier : IWebhookSignatureVerifier
{
    public PaymentProvider Provider => PaymentProvider.Paystack;

    public Result Verify(string rawPayload, string signatureHeader, string secret, CancellationToken cancelToken)
    {
        byte[] keyBytes = System.Text.Encoding.UTF8.GetBytes(secret);
        byte[] payloadBytes = System.Text.Encoding.UTF8.GetBytes(rawPayload);

        using var hmac = new System.Security.Cryptography.HMACSHA512(keyBytes);
        byte[] computedHash = hmac.ComputeHash(payloadBytes);
        string computedSignature = Convert.ToHexString(computedHash).ToLowerInvariant();

        return computedSignature == signatureHeader
            ? Result.Success()
            : Result.Failure(PaymentErrors.InvalidWebhookSignature);
    }
}
