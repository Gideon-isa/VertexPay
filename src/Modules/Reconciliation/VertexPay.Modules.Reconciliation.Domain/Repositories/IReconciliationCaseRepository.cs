using VertexPay.Modules.Reconciliation.Domain.Entities;

namespace VertexPay.Modules.Reconciliation.Domain.Repositories;

internal interface IReconciliationCaseRepository
{
    Task<ReconciliationCase?> GetByIdAsync(Guid caseId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReconciliationCase>> GetByTransactionIdAsync(Guid transactionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Backs the admin review queue (PRD §4.13) and the scheduled job's re-check pass.
    /// </summary>
    Task<IReadOnlyList<ReconciliationCase>> GetUnresolvedAsync(CancellationToken cancellationToken = default);

    void Insert(ReconciliationCase reconciliationCase);
}
