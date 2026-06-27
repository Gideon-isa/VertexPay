using VertexPay.Modules.UtilityVending.Domain.Entities;

namespace VertexPay.Modules.UtilityVending.Domain.Repositories;

public interface IFulfillmentRepository
{
    Task<FulfillmentRecord?> GetByIdAsync(Guid fulfillmentRecordId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Used by Reconciliation's "Paid, no fulfillment" check (§4.9) — a null result for
    /// a Paid transaction means fulfillment was never attempted.
    /// </summary>
    Task<FulfillmentRecord?> GetByTransactionIdAsync(Guid transactionId, CancellationToken cancellationToken = default);

    void Insert(FulfillmentRecord fulfillmentRecord);
}
