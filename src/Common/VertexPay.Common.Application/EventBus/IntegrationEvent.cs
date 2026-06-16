using VertexPay.Common.Application.EventBus;

namespace VertexPay.Common.Application.EventBus;

public abstract class IntegrationEvent : IIntegrationEvent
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
