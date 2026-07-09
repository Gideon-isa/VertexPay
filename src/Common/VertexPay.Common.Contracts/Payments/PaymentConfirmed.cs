using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Common.Messages.Payments;

public sealed record PaymentConfirmed(
    Guid TransactionId, 
    Guid PaymentId, 
    Guid WalletId,
    Guid UserId,
    decimal Amount, 
    string Currency, 
    DateTimeOffset ConfirmedAt);
