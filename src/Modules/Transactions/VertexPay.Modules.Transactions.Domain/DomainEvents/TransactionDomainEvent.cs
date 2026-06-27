using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Transactions.Domain.Enum;

namespace VertexPay.Modules.Transactions.Domain.DomainEvents;

public sealed partial class TransactionCreatedDomainEvent(Guid TransactionId, TransactionType TransactionType, Guid UserId, Money Amount) : DomainEvent
{
    public Guid TransactionId { get; set; } = TransactionId;
    public TransactionType Type { get; set; } = TransactionType;
    public Guid UserId { get; set; } = UserId;
    public Money Amount { get; set; } = Amount;
}
