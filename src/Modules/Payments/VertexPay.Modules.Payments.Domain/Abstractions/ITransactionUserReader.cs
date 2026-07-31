using VertexPay.Common.Domain;

namespace VertexPay.Modules.Payments.Domain.Abstractions;

/// <summary>
/// Payments module's view of "I need to know which user this transaction belongs
/// to." Implemented by Transactions module's Infrastructure layer.
/// </summary>
public interface ITransactionUserReader
{
    Task<Result<Guid>> GetUserIdAsync(Guid transactionId, CancellationToken cancelToken);
}
