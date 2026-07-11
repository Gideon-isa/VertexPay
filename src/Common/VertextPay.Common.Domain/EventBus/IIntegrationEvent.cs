namespace VertexPay.Common.Domain.EventBus;

public interface IIntegrationEvent
{
    Guid Id { get; }
    DateTimeOffset OccurredOnUtc { get; }
}
