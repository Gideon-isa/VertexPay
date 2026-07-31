using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Application.Abstractions;
using VertexPay.Modules.Payments.Domain.Enum;
using VertexPay.Modules.Payments.Domain.Errors;

namespace VertexPay.Modules.Payments.Infrastructure.Security;

internal sealed class WebhookSignatureVerifierResolver : IWebhookSignatureVerifierResolver
{
    private readonly Dictionary<PaymentProvider, IWebhookSignatureVerifier> _verifiers;
    public WebhookSignatureVerifierResolver(IEnumerable<IWebhookSignatureVerifier> verifiers)
    {
        _verifiers = verifiers.ToDictionary(v => v.Provider);
    }
    public Result<IWebhookSignatureVerifier> Resolve(PaymentProvider provider)
    {
        return _verifiers.TryGetValue(provider, out IWebhookSignatureVerifier? verifier)
            ? Result.Success(verifier)
            : Result.Failure<IWebhookSignatureVerifier>(PaymentErrors.UnsupportedProvider(provider));
    }
}
