using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Refunds.Domain.Enums;

namespace VertexPay.Modules.Refunds.Domain.Entities;

public sealed class RefundRequest : AggregateRoot<Guid>
{
    private RefundRequest(Guid transactionId, Money amount, string reason, RefundInitiator initiator, Guid? adminId)
    {
        TransactionId = transactionId;
        Amount = amount;
        Reason = reason;
        Initiator = initiator;
        AdminId = adminId;
    }

    public Guid TransactionId { get; }

    public Money Amount { get; }

    public string Reason { get; }

    public RefundInitiator Initiator { get; }

    /// <summary>
    /// Required when Initiator is Admin (PRD §4.10: "requires admin ID, reason, and
    /// approval"); must be null when Initiator is System.
    /// </summary>
    public Guid? AdminId { get; }

    public static Result<RefundRequest> Create(Guid transactionId, Money amount, string reason, RefundInitiator initiator, Guid? adminId = null)
    {
        if (transactionId == Guid.Empty)
        {
            return Result.Failure<RefundRequest>(new DomainError("400", "Refund.InvalidTransactionId A refund request must be linked to a valid transaction.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            return Result.Failure<RefundRequest>(
                new DomainError("400","Refund.ReasonRequired A reason is required for a refund.", ErrorType.Failure));
        }

        if (initiator == RefundInitiator.Admin && adminId is null)
        {
            return Result.Failure<RefundRequest>(new DomainError("400", "Refund.AdminIdRequiredForManualRefund,An admin id is required for an admin-initiated refund.", ErrorType.Failure));
        }

        if (initiator == RefundInitiator.System && adminId is not null)
        {
            return Result.Failure<RefundRequest>(new DomainError("400", "Refund.AdminIdNotAllowedForSystemRefund, A system-initiated refund must not carry an admin id.", ErrorType.Failure));
        }

        return new RefundRequest(transactionId, amount, reason, initiator, adminId);
    }
}
