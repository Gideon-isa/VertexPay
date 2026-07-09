namespace VertexPay.Common.Domain.EventBus;

public abstract record IntegrationEvent : IIntegrationEvent
{
    protected IntegrationEvent()
    {
        
    }
    protected IntegrationEvent(Guid id, DateTime occuredOnUtc)
    {
        Id = id;
        OccurredOnUtc = occuredOnUtc;
    }
    public Guid Id { get; init; }

    public DateTime OccurredOnUtc { get; init; }
}
