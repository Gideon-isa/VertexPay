using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Domain.Enum;

namespace VertexPay.Modules.Payments.Domain.Errors;

public static class PaymentErrors
{
    public static DomainError InvalidWebhookSignature { get; set; }
    public static DomainError InvalidCurrency(string currency) => new DomainError("400", $"invalid currency {currency}", ErrorType.Failure);

    public static DomainError AlreadyInitiated(Guid id) => new("400", $"transaction with id: {id} already initiated", ErrorType.Failure);

    public static DomainError NotFoundByProviderReference(string providerReference)
    {
        throw new NotImplementedException();
    }

    public static DomainError TransactionNotFound(Guid transactionId)
    {
        throw new NotImplementedException();
    }

    public static DomainError UnsupportedProvider(PaymentProvider provider)
    {
        throw new NotImplementedException();
    }

    public static DomainError InvalidPaymentProvider(string currency)
    {
        throw new NotImplementedException();
    }
}
