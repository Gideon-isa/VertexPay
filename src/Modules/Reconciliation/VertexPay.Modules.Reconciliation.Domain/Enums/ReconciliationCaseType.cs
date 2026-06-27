namespace VertexPay.Modules.Reconciliation.Domain.Enums;

public enum ReconciliationCaseType
{
    PaidNoFulfillment = 1,
    FulfillmentFailedRetriesExhausted = 2,
    DuplicatePaymentDetected = 3,
    ProviderSuccessNoTokenDelivered = 4,
    LedgerMismatch = 5
}
