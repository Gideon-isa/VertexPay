namespace VertextPay.Common.Domain.Event;

public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent() 
    { 
        Id = Guid.NewGuid();
        OccurredOnUtc = DateTime.UtcNow;
    }

    protected DomainEvent(Guid id, DateTime occuredOnUtc)
    {
        Id = id;
        OccurredOnUtc = occuredOnUtc;
    }


    public Guid Id { get; set; }

    public DateTime OccurredOnUtc { get; set; }
}
