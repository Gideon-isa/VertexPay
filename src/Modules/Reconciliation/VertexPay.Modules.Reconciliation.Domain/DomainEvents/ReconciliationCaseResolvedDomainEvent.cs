using VertexPay.Common.Domain;

namespace VertexPay.Modules.Reconciliation.Domain.DomainEvents;

public sealed class ReconciliationCaseResolvedDomainEvent(Guid CaseId, Guid TransactionId, Guid AdminId, string Resolution) : DomainEvent
{
    public Guid CaseId { get; set; } = CaseId;
    public Guid TransactionId { get; set; } = TransactionId;
    public Guid AdminId { get; set; } = AdminId;
    public string Resolution { get; set; } = Resolution;

}

