namespace VertexPay.Modules.Notifications.Domain.Enums;

public enum NotificationEvent
{
    PaymentConfirmed = 1,
    WalletCredited = 2,
    UtilityDelivered = 3,
    FulfillmentFailed = 4,
    RefundProcessed = 5,
    ReconciliationAlert = 6
}
