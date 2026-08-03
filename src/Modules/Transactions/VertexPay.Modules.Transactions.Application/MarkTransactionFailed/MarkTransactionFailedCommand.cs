namespace VertexPay.Modules.Transactions.Application.MarkTransactionFailed;

public sealed record MarkTransactionFailedCommand(Guid TransactionId, string Reason);
