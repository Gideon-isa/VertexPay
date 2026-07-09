namespace VertexPay.Common.Messages.Refunds;

public sealed record WalletRefunded(
    Guid TransactionId,
    Guid WalletId,
    Guid UserId,
    decimal Amount,
    string Currency,
    DateTimeOffset RefundedAt);
