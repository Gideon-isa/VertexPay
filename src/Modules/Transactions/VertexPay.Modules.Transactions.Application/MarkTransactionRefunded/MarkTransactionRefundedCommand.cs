namespace VertexPay.Modules.Transactions.Application.MarkTransactionRefunded;

public sealed record MarkTransactionRefundedCommand(Guid TransactionId, decimal RefundAmount, string Currency);




