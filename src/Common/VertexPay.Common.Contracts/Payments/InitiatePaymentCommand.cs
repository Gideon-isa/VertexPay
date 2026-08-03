using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Common.Messages.Payments;

public sealed record InitiatePaymentCommand(
    Guid TransactionId, decimal Amount, string Currency, string CustomerReference, string PaymentProvider);

