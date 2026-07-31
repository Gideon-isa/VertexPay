using VertexPay.Common.Domain.EventBus;
using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Common.Messages.Payments;

public sealed record PaymentConfirmedIntegrationEvent(
    Guid TransactionId, 
    Guid PaymentId, 
    decimal Amount, 
    Guid UserId,
    string Currency, 
    DateTimeOffset ConfirmedAt) : IntegrationEvent;
