using VertexPay.Common.Application.Messaging.Notification;
using VertexPay.Common.Application.Messaging.Request;

namespace VertexPay.Common.Application.Messaging.Mediator;

public sealed class CustomMediator(IServiceProvider serviceProvider) : ICustomMediator
{
    public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken) where TNotification : ICustomNotification
    {
        throw new NotImplementedException();
    }

    public Task<TResponse> Send<TResponse>(ICustomRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
