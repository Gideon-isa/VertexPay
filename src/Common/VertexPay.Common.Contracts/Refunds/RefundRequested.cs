namespace VertexPay.Common.Messages.Refunds;

public sealed record RefundRequested(
    Guid RefundRequestId,
    Guid TransactionId,
    decimal Amount,
    string Currency,
    string Initiator,
    Guid? AdminId,
    DateTimeOffset RequestedAt);
