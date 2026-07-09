namespace VertexPay.Modules.Ledger.Application.PostRefund;

public sealed record PostRefundCommand(Guid OriginalBusinessTransactionId, Guid RefundBusinessTransactionId);


