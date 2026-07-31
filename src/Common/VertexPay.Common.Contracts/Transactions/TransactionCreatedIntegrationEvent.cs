using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Transactions;

public sealed record TransactionCreatedIntegrationEvent : IntegrationEvent
{
    public Guid TransactionId { get; init; }
    public string Type { get; init; }
    public Guid UserId { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; }
    public DateTimeOffset CreatedAt { get; init; }

    public TransactionCreatedIntegrationEvent(Guid id, DateTimeOffset occurredAt, Guid transactionId, string type, Guid userId, decimal amount, string currency, DateTimeOffset createdAt) : base (id, occurredAt)
    {
        TransactionId = transactionId;
        Type = type;
        UserId = userId;
        Amount = amount;
        Currency = currency;
        CreatedAt = createdAt;
    }
}


