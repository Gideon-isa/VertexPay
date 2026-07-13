namespace VertexPay.Common.Domain;

public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        OccurredAt = DateTimeOffset.Now;
    }

    protected DomainEvent(Guid id, DateTimeOffset occuredOnUtc)
    {
        Id = id;
        OccurredAt = occuredOnUtc;
    }
    public Guid Id { get; set; }

    public DateTimeOffset OccurredAt { get; set; }
}
