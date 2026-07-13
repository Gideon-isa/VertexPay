namespace VertexPay.Common.Domain.EventBus;

public abstract record IntegrationEvent : IIntegrationEvent
{
    protected IntegrationEvent()
    {
        
    }
    protected IntegrationEvent(Guid id, DateTimeOffset occuredAt)
    {
        Id = id;
        OccurredAt = occuredAt;
    }
    public Guid Id { get; init; }

    public DateTimeOffset OccurredAt { get; init; }
}
