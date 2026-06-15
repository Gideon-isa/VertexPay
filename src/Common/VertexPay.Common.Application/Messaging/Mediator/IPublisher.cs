using VertexPay.Common.Application.Messaging.Notification;

namespace VertexPay.Common.Application.Messaging.Mediator;

public interface IPublisher
{
    /// <summary>
    /// Publishes a notification of a specific type to registered handlers.
    /// </summary>
    /// <typeparam name="TNotification"></typeparam>
    /// <param name="notification"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken) where TNotification : ICustomNotification;
}
