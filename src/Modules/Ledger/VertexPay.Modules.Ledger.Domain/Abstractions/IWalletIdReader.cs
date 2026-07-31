using VertexPay.Common.Domain;

namespace VertexPay.Modules.Ledger.Domain.Abstractions;

public interface IWalletIdReader
{
    Task<Result<Guid>> GetWalletIdByUserIdAsync(Guid userId, CancellationToken cancelToken);
}
