namespace VertexPay.Common.Messages.Transactions;

public sealed record FulfillmentRequested(
    Guid TransactionId,
    Guid ProviderId,
    Guid WalletId,
    string Type,
    string RecipientReference,
    decimal Amount,
    string Currency,
    string IdempotencyKey,
    DateTimeOffset RequestedAt);
