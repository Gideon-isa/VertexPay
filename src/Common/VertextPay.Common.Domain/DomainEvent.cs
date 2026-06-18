namespace VertexPay.Common.Domain;

public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        OccurredAtUtc = DateTime.UtcNow;
    }

    protected DomainEvent(Guid id, DateTime occuredOnUtc)
    {
        Id = id;
        OccurredAtUtc = occuredOnUtc;
    }
    public Guid Id { get; set; }

    public DateTime OccurredAtUtc { get; set; }
}
