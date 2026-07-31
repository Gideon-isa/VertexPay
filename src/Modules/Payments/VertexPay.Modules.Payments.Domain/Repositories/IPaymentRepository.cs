using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Domain.Entities;
using VertexPay.Modules.Payments.Domain.Enum;

namespace VertexPay.Modules.Payments.Domain.Repositories;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(Guid paymentId, CancellationToken cancelToken = default);

    Task<Payment?> GetByTransactionIdAsync(Guid transactionId, CancellationToken cancelToken = default);

    /// <summary>
    /// Used to resolve an inbound webhook back to the Payment it concerns, after
    /// signature verification and dedup have already happened in Infrastructure.
    /// </summary>
    Task<Payment?> GetByProviderReferenceAsync(string providerReference, CancellationToken cancelToken = default);

    Task AddAsync(Payment payment, CancellationToken cancelToken = default);
}
