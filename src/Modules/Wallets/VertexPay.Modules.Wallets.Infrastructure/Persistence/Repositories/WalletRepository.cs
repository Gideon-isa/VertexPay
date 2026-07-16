using VertexPay.Modules.Wallets.Domain;
using VertexPay.Modules.Wallets.Domain.Entities;
using VertexPay.Modules.Wallets.Infrastructure.Database;

namespace VertexPay.Modules.Wallets.Infrastructure.Persistence.Repositories;

public sealed class WalletRepository(WalletDbContext walletDbContext) : IWalletRepository
{
    public void Add(Wallet wallet) => walletDbContext.Wallet.Add(wallet);

    public Task<Wallet?> GetByIdAsync(Guid walletId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Wallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
