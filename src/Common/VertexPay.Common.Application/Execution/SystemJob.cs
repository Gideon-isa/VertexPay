namespace VertexPay.Common.Application.Execution;

public enum SystemJob
{
    Reconciliation = 0,
    RetryQueue = 1,
    WebhookHandler = 2,
    RefundAutoTrigger = 3,
}
