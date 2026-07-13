using VertexPay.Common.Domain;

namespace VertexPay.Common.Application.Messaging;

public abstract class DomainEventHandler<TDomainEvent> : IDomainEventHandler<TDomainEvent>
    where TDomainEvent : IDomainEvent
{
    public abstract Task Handle(TDomainEvent domainEvent, CancellationToken cancelToken = default);

    public Task Handle(IDomainEvent domainEvent, CancellationToken cancelToken = default)
    {
        return Handle((TDomainEvent)domainEvent, cancelToken);
    }
}

