using VertexPay.Common.Domain;
using VertexPay.Modules.Reconciliation.Domain.DomainEvents;
using VertexPay.Modules.Reconciliation.Domain.Enums;

namespace VertexPay.Modules.Reconciliation.Domain.Entities;

public class ReconciliationCase : AggregateRoot<Guid>
{
    private ReconciliationCase()
    {
        // EF Core
    }

    private ReconciliationCase(Guid id, Guid transactionId, ReconciliationCaseType caseType, string details, ReconciliationCaseStatus status, DateTimeOffset detectedAtUtc)
        : base(id)
    {
        TransactionId = transactionId;
        CaseType = caseType;
        Details = details;
        Status = status;
        DetectedAtUtc = detectedAtUtc;
    }

    public Guid TransactionId { get; private set; }

    public ReconciliationCaseType CaseType { get; private set; }

    public ReconciliationCaseStatus Status { get; private set; }

    public string Details { get; private set; } = null!;

    public DateTimeOffset DetectedAtUtc { get; private set; }

    public Guid? ResolvedByAdminId { get; private set; }

    public string? Resolution { get; private set; }

    public DateTimeOffset? ResolvedAtUtc { get; private set; }

    /// <summary>
    /// LedgerMismatch cases are created directly into Escalated — see
    /// ReconciliationCaseStatus remarks. Every other case type starts at Open.
    /// </summary>
    public static Result<ReconciliationCase> Create(Guid transactionId, ReconciliationCaseType caseType, string details)
    {
        if (transactionId == Guid.Empty)
        {
            return Result.Failure<ReconciliationCase>(new DomainError("400", "Reconciliation.InvalidTransactionId A reconciliation case must be linked to a valid transaction.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(details))
        {
            return Result.Failure<ReconciliationCase>(new DomainError("400", "Reconciliation.DetailsRequired Details describing what was detected are required.", ErrorType.Failure));
        }

        ReconciliationCaseStatus initialStatus = caseType == ReconciliationCaseType.LedgerMismatch
            ? ReconciliationCaseStatus.Escalated
            : ReconciliationCaseStatus.Open;

        var reconciliationCase = new ReconciliationCase(Guid.NewGuid(), transactionId, caseType, details, initialStatus, DateTimeOffset.Now);

        reconciliationCase.Raise(new ReconciliationCaseDetectedDomainEvent(reconciliationCase.Id, transactionId, caseType, initialStatus));

        return reconciliationCase;
    }

    public Result Escalate()
    {
        if (Status != ReconciliationCaseStatus.Open)
        {
            return Result.Failure(new DomainError("400", $"Reconciliation.InvalidTransition Cannot transition a reconciliation case from '{Status}' to '{ReconciliationCaseStatus.Escalated}'.", ErrorType.Failure));
        }

        Status = ReconciliationCaseStatus.Escalated;
        Raise(new ReconciliationCaseEscalatedDomainEvent(Id, TransactionId, CaseType));

        return Result.Success();
    }

    public Result Resolve(Guid adminId, string resolution)
    {
        if (Status == ReconciliationCaseStatus.Resolved)
        {
            return Result.Failure(new DomainError("400", $"Reconciliation.InvalidTransition Cannot transition a reconciliation case from '{Status}' to '{ReconciliationCaseStatus.Resolved}'.", ErrorType.Failure));
        }

        if (adminId == Guid.Empty)
        {
            return Result.Failure(new DomainError("400", "Reconciliation.AdminIdRequired An admin id is required to resolve or escalate a case.", ErrorType.Failure));
        }

        if (string.IsNullOrWhiteSpace(resolution))
        {
            return Result.Failure(new DomainError("400", "RReconciliation.ResolutionRequired\", \"A resolution note is required to resolve a case.", ErrorType.Failure));
        }

        Status = ReconciliationCaseStatus.Resolved;
        ResolvedByAdminId = adminId;
        Resolution = resolution;
        ResolvedAtUtc = DateTimeOffset.Now;

        Raise(new ReconciliationCaseResolvedDomainEvent(Id, TransactionId, adminId, resolution));

        return Result.Success();
    }

}
