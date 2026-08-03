using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Transactions.Domain.Enum;
using VertexPay.Modules.Transactions.Domain.ValueObjects;

namespace VertexPay.Modules.Transactions.Domain.DomainEvents;

public sealed class TransactionRequiresFulfillmentDomainEvent(
    Guid TransactionId, 
    Guid ProviderId, 
    TransactionType Type,
    Money Money, 
    string RecipientReference, 
    string? AdditionalDetails,
    IdempotencyKey Idempotency,
    Guid WalletId) : DomainEvent
{
    public Guid TransactionId { get; init; } = TransactionId;
    public Guid ProviderId { get; init; } = ProviderId;
    public TransactionType TransactionType { get; init; } = Type;
    public Money Money { get; init; } = Money;
    public string RecipientReference { get; init; } = RecipientReference;
    public string? AdditionalDetails { get; init; } = AdditionalDetails;
    public Guid WalletId { get; init; } = WalletId; 
    public IdempotencyKey Idempotency { get; init; } = Idempotency;
}

