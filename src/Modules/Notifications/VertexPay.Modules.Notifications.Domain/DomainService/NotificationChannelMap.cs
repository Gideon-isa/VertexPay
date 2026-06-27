using VertexPay.Modules.Notifications.Domain.Enums;

namespace VertexPay.Modules.Notifications.Domain.ValueObjects;

public static class NotificationChannelMap
{
    public static IReadOnlyList<(NotificationChannel Channel, NotificationAudience Audience)> For(NotificationEvent notificationEvent)
    {
        return notificationEvent switch
        {
            NotificationEvent.PaymentConfirmed => new[]
            {
                (NotificationChannel.Sms, NotificationAudience.User),
                (NotificationChannel.InApp, NotificationAudience.User)
            },
            NotificationEvent.WalletCredited => new[]
            {
                (NotificationChannel.Sms, NotificationAudience.User),
                (NotificationChannel.InApp, NotificationAudience.User),
                (NotificationChannel.Email, NotificationAudience.User)
            },
            NotificationEvent.UtilityDelivered => new[]
            {
                (NotificationChannel.Sms, NotificationAudience.User),
                (NotificationChannel.InApp, NotificationAudience.User)
            },
            NotificationEvent.FulfillmentFailed => new[]
            {
                (NotificationChannel.Sms, NotificationAudience.User),
                (NotificationChannel.InApp, NotificationAudience.User),
                (NotificationChannel.Email, NotificationAudience.Admin)
            },
            NotificationEvent.RefundProcessed => new[]
            {
                (NotificationChannel.Sms, NotificationAudience.User),
                (NotificationChannel.InApp, NotificationAudience.User),
                (NotificationChannel.Email, NotificationAudience.User)
            },
            NotificationEvent.ReconciliationAlert => new[]
            {
                (NotificationChannel.Email, NotificationAudience.Admin),
                (NotificationChannel.Slack, NotificationAudience.Engineering)
            },
            _ => throw new ArgumentOutOfRangeException(nameof(notificationEvent), notificationEvent, "Unmapped notification event.")
        };
    }
}
