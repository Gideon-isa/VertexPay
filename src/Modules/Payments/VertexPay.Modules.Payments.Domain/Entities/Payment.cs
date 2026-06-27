using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Payments.Domain.DomainEvents;
using VertexPay.Modules.Payments.Domain.Enum;
using static System.Net.WebRequestMethods;

namespace VertexPay.Modules.Payments.Domain.Entities;

public sealed class Payment : AggregateRoot<Guid>
{
    private Payment()
    {
        // EF Core
    }

    private Payment(Guid id, Guid transactionId, PaymentProvider provider, string providerReference, Money amount, DateTime createdAtUtc)
        : base(id)
    {
        TransactionId = transactionId;
        Provider = provider;
        ProviderReference = providerReference;
        Amount = amount;
        Status = PaymentStatus.Initiated;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;
    }

    public Guid TransactionId { get; private set; }

    public PaymentProvider Provider { get; private set; }

    public string ProviderReference { get; private set; } = null!;

    /// <summary>
    /// Not in the PRD's §6 data model row — added so MarkSuccess can verify the webhook's
    /// confirmed amount against what was actually initiated. Flag the §6 table for an
    /// update if you want the schema to stay in sync with this.
    /// </summary>
    public Money Amount { get; private set; } = null!;

    public PaymentStatus Status { get; private set; }

    public string? FailureReason { get; private set; }

    public string? LastWebhookPayloadHash { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    /// <summary>
    /// Records a payment session that has already been created with the provider —
    /// providerReference is whatever Paystack's initialize-transaction call returned, not
    /// something generated locally.
    /// </summary>
    public static Result<Payment> Create(Guid transactionId, PaymentProvider provider, string providerReference, Money amount)
    {
        if (transactionId == Guid.Empty)
        {
            return Result.Failure<Payment>(new DomainError("400", "Payment.InvalidTransactionId. A payment must be linked to a valid transaction.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(providerReference))
        {
            return Result.Failure<Payment>(new DomainError("400", "Payment.ProviderReferenceRequired, A provider reference is required to record a payment session.", ErrorType.Failure));
        }

        if (amount.IsZero)
        {
            return Result.Failure<Payment>(new DomainError("400", "Payment.AmountMustBePositive, A payment amount must be greater than zero.", ErrorType.Failure));
        }

        var payment = new Payment(Guid.NewGuid(), transactionId, provider, providerReference, amount, DateTime.UtcNow);

        payment.Raise(new PaymentInitiatedDomainEvent(payment.Id, transactionId, provider, amount));

        return payment;
    }

    /// <summary>
    /// User has submitted payment details; awaiting provider confirmation. Purely an
    /// internal status signal — no domain event, since nothing outside this aggregate
    /// needs to react to "still waiting."
    /// </summary>
    public Result MarkPending()
    {
        if (Status != PaymentStatus.Initiated)
        {
            return Result.Failure(new DomainError("400", $"Cannot transition a payment from '{Status}' to '{PaymentStatus.Pending}'", ErrorType.Failure));
        }

        Status = PaymentStatus.Pending;
        Touch();

        return Result.Success();
    }

    /// <summary>
    /// Valid from Initiated or Pending — webhooks routinely arrive before any
    /// redirect-based callback would have moved this to Pending first.
    /// confirmedAmount must equal the amount this payment was initiated for; a mismatch
    /// is rejected rather than silently accepted (see PaymentErrors.AmountMismatch).
    /// </summary>
    public Result MarkSuccess(Money confirmedAmount, string webhookPayloadHash)
    {
        if (Status != PaymentStatus.Initiated && Status != PaymentStatus.Pending)
        {
            return Result.Failure(new DomainError("400", $"Cannot transition a payment from '{Status}' to '{PaymentStatus.Success}'", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(webhookPayloadHash))
        {
            return Result.Failure(new DomainError("400", $"Payment.WebhookPayloadHashRequired, A webhook payload hash is required when recording a provider-confirmed outcome.", ErrorType.Failure));
        }

        if (confirmedAmount != Amount)
        {
            return Result.Failure(new DomainError("400", $"Payment.AmountMismatch Webhook-confirmed amount does not match the amount initiated for this payment.", ErrorType.Failure));
        }

        Status = PaymentStatus.Success;
        LastWebhookPayloadHash = webhookPayloadHash;
        Touch();

        Raise(new PaymentConfirmedDomainEvent(Id, TransactionId, Amount));

        return Result.Success();
    }

    public Result MarkFailed(string reason, string webhookPayloadHash)
    {
        if (Status != PaymentStatus.Initiated && Status != PaymentStatus.Pending)
        {
            return Result.Failure(new DomainError("400", $"Cannot transition a payment from '{Status}' to '{PaymentStatus.Failed}'", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            return Result.Failure(new DomainError("400", "Payment.FailureReasonRequired A reason is required to mark a payment as failed.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(webhookPayloadHash))
        {
            return Result.Failure(new DomainError("400", $"Payment.WebhookPayloadHashRequired, A webhook payload hash is required when recording a provider-confirmed outcome.", ErrorType.Failure));
        }

        Status = PaymentStatus.Failed;
        FailureReason = reason;
        LastWebhookPayloadHash = webhookPayloadHash;
        Touch();

        Raise(new PaymentFailedDomainEvent(Id, TransactionId, reason));

        return Result.Success();
    }

    /// <summary>
    /// Provider reversed a previously successful payment (PRD §5.4). Only valid from
    /// Success.
    /// </summary>
    public Result MarkReversed(string webhookPayloadHash)
    {
        if (Status != PaymentStatus.Success)
        {
            return Result.Failure(new DomainError("400", $"Cannot transition a payment from '{Status}' to '{PaymentStatus.Reversed}'", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(webhookPayloadHash))
        {
            return Result.Failure(new DomainError("400", $"Payment.WebhookPayloadHashRequired, A webhook payload hash is required when recording a provider-confirmed outcome.", ErrorType.Failure));
        }

        Status = PaymentStatus.Reversed;
        LastWebhookPayloadHash = webhookPayloadHash;
        Touch();

        Raise(new PaymentReversedDomainEvent(Id, TransactionId, Amount));

        return Result.Success();
    }

    private void Touch() => UpdatedAtUtc = DateTime.UtcNow;

}
