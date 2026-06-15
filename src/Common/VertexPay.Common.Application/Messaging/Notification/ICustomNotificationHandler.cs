namespace VertexPay.Common.Application.Messaging.Notification;

/// <summary>
/// Defines a handler for processing custom notifications. Implementers of this interface will handle specific types of notifications that implement the ICustomNotification interface. 
/// The Handle method is responsible for processing the notification and can be asynchronous, allowing for non-blocking operations.
/// </summary>
/// <typeparam name="TNotification"></typeparam>
public interface ICustomNotificationHandler<in TNotification> where TNotification : ICustomNotification
{
    Task Handle(TNotification notification, CancellationToken cancellationToken);
}
