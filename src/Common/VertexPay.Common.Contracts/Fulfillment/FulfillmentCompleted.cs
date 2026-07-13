namespace VertexPay.Common.Messages.Fulfillment;

public sealed record FulfillmentCompleted(
    Guid TransactionId,
    Guid UserId,
    string ProviderReference,
    string? Token,
    string? ActivationCode,
    DateTimeOffset CompletedAt);

