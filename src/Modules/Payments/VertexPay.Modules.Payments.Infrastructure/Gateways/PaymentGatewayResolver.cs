using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Application.Abstractions;
using VertexPay.Modules.Payments.Domain.Enum;
using VertexPay.Modules.Payments.Domain.Errors;

namespace VertexPay.Modules.Payments.Infrastructure.Gateways;

internal sealed class PaymentGatewayResolver : IPaymentGatewayClientResolver
{
    private readonly Dictionary<PaymentProvider, IPaymentGatewayClient> _paymentProviders;

    public PaymentGatewayResolver(IEnumerable<IPaymentGatewayClient> paymentClients)
    {
        _paymentProviders = paymentClients.ToDictionary(c => c.Provider);
    }
    public Result<IPaymentGatewayClient> Resolve(PaymentProvider provider)
    {
        return _paymentProviders.TryGetValue(provider, out IPaymentGatewayClient client)
            ? Result.Success(client)
            : Result.Failure<IPaymentGatewayClient>(PaymentErrors.UnsupportedProvider(provider));
    }
}
