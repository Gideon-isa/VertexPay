using VertexPay.Common.Domain.EventBus;
using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Common.Messages.Payments;

public sealed record PaymentConfirmedIntegrationEvent(
    Guid TransactionId, 
    Guid PaymentId, 
    Guid WalletId,
    Guid UserId,
    decimal Amount, 
    string Currency, 
    DateTimeOffset ConfirmedAt) : IntegrationEvent;
