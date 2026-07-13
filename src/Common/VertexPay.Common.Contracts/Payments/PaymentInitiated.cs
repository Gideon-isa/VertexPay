using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Payments;

public sealed record PaymentInitiated(
    Guid TransactionId,
    Guid PaymentId,
    string Provider,
    decimal Amount,
    string Currency,
    DateTimeOffset InitiatedAt) : IntegrationEvent;
