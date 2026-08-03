using VertexPay.Common.Domain;

namespace VertexPay.Common.Domain.Abstractions;

public interface IWalletIdReader
{
    Task<Result<Guid>> GetWalletIdByUserIdAsync(Guid userId, CancellationToken cancelToken);
}
