namespace VertexPay.Common.Domain.Authorization;

public enum SystemJob
{
    Reconciliation = 0,
    RetryQueue = 1,
    WebhookHandler = 2,
    RefundAutoTrigger = 3,
    HealthCheckJob = 4,
}
