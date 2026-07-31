using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Domain.Enum;

namespace VertexPay.Modules.Payments.Application.Abstractions;

public interface IPaymentGatewayClientResolver
{
    Result<IPaymentGatewayClient> Resolve(PaymentProvider provider);
}
