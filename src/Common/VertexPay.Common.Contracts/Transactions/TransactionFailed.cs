namespace VertexPay.Common.Messages.Transactions;

public sealed record TransactionFailed(
    Guid TransactionId,
    string Reason,
    bool RefundTriggered,
    DateTimeOffset FailedAt);
