namespace VertexPay.Common.Domain;

public interface IDomainEvent 
{
    Guid Id { get; }
    DateTimeOffset OccurredAt { get; }
}
