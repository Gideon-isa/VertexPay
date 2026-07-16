using VertexPay.Modules.Wallets.Domain.Entities;

namespace VertexPay.Modules.Wallets.Domain;

public interface IWalletRepository
{
    void Add(Wallet wallet);
    Task<Wallet?> GetByIdAsync(Guid walletId, CancellationToken cancellationToken);
    Task<Wallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
}
