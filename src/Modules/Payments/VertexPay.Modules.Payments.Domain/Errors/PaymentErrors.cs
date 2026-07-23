using VertexPay.Common.Domain;

namespace VertexPay.Modules.Payments.Domain.Errors;

public static class PaymentErrors
{
    public static DomainError AlreadyInitiated(Guid id) => new("400", $"transaction with id: {id} already initiated", ErrorType.Failure);
}
