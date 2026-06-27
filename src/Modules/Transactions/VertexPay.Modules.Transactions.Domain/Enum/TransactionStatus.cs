namespace VertexPay.Modules.Transactions.Domain.Enum;

public enum TransactionStatus
{
    Pending = 1,
    Paid = 2,
    Processing = 3,
    Completed = 4,
    Failed = 5,
    Reversed = 6,
    Refunded = 7
}
