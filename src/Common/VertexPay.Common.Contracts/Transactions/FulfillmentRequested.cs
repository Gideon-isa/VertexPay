using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Transactions;

public sealed record FulfillmentRequested : IntegrationEvent
{
    public Guid TransactionId { get; init; }
    public Guid WalletId { get; init; }
    public Guid ProviderId { get; init; }
    public string Type { get; init; }
    public string RecipientReference { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; }
    public string IdempotencyKey { get; init; }
    public DateTimeOffset RequestedAt { get; init; }

    public FulfillmentRequested(Guid id, DateTimeOffset occuredAt, Guid transactionId, Guid walletId, Guid providerId,  string type, string recipientReference, decimal amount, string currency, string idempotencyKey, DateTimeOffset requestedAt) : base (id, occuredAt)
    {
        TransactionId = transactionId;
        WalletId = walletId;
        ProviderId = providerId;
        Type = type;
        RecipientReference = recipientReference;
        Amount = amount;
        Currency = currency;
        IdempotencyKey = idempotencyKey;
        RequestedAt = requestedAt;
    }
}
    

