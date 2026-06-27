using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Refunds.Domain.Service;

public static class RefundPolicy
{
    public static Result<Money> ValidateAmount(Money originalTransactionAmount, Money requestedRefundAmount)
    {
        if (requestedRefundAmount.Currency != originalTransactionAmount.Currency)
        {
            return Result.Failure<Money>(new DomainError("400", "Refund.CurrencyMismatch The refund amount's currency must match the original transaction's currency.", ErrorType.Failure));
        }

        if (requestedRefundAmount.Amount > originalTransactionAmount.Amount)
        {
            return Result.Failure<Money>(new DomainError("400", "Refund.RefundExceedsOriginalAmount Refund amount exceeds the original transaction amount.", ErrorType.Failure));
        }
        return requestedRefundAmount;
    }
}
