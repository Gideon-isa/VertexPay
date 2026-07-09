namespace VertexPay.Common.Messages.Transactions;

public sealed record TransactionCreated(
    Guid TransactionId,
    string Type,
    Guid UserId,
    decimal Amount,
    string Currency,
    DateTimeOffset CreatedAt);
