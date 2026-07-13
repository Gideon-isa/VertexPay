using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Payments;

public sealed record PaymentFailed(
    Guid TransactionId,
    Guid PaymentId,
    string Reason,
    DateTimeOffset FailedAt) : IntegrationEvent;
