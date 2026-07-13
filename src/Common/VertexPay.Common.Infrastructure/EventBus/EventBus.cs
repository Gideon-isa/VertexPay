using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Domain.EventBus;
using Wolverine;

namespace VertexPay.Common.Infrastructure.EventBus;

internal sealed class EventBus(IMessageBus bus) : IEventBus
{
    public async Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken = default) 
        where T : IIntegrationEvent
    {
        await bus.PublishAsync<T>(integrationEvent);
    }
}
