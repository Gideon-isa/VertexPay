using VertexPay.Common.Domain;


namespace VertexPay.Common.Application.Messaging;

public interface IDomainEventHandler<in TDomainEvent> : IDomainEventHandler
    where TDomainEvent : IDomainEvent
{
    Task Handle(TDomainEvent domainEvent, CancellationToken cancelToken = default);
}



public interface IDomainEventHandler
{
    Task Handle(IDomainEvent domainEvent, CancellationToken cancelToken = default);
}

