using VertexPay.Common.Domain;
using VertexPay.Modules.Reconciliation.Domain.Enums;

namespace VertexPay.Modules.Reconciliation.Domain.DomainEvents;

public sealed class ReconciliationCaseEscalatedDomainEvent(Guid CaseId, Guid TransactionId, ReconciliationCaseType CaseType) : DomainEvent
{
    public Guid CaseId { get; set; } = CaseId;
    public Guid TransactionId { get; set; } = TransactionId;
    public ReconciliationCaseType CaseType { get; set; } = CaseType;
}

