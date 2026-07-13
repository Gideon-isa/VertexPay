namespace VertexPay.Common.Messages.Fulfillment;

public sealed record FulfillmentFailed(
    Guid TransactionId,
    Guid UserId,
    Guid ProviderId,
    string Reason,
    int RetryCount,
    DateTimeOffset FailedAt);

