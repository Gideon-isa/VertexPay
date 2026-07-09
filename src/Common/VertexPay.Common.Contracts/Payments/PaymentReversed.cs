using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Payments;

public sealed record PaymentReversed(
    Guid TransactionId,
    Guid PaymentId,
    decimal Amount,
    string Currency,
    DateTimeOffset ReversedAt) : IntegrationEvent;
