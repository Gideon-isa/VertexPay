using Microsoft.EntityFrameworkCore;
using VertexPay.Modules.Wallets.Domain;
using VertexPay.Modules.Wallets.Domain.Entities;
using VertexPay.Modules.Wallets.Infrastructure.Database;

namespace VertexPay.Modules.Wallets.Infrastructure.Persistence.Repositories;

public sealed class WalletRepository(WalletDbContext walletDbContext) : IWalletRepository
{
    public void Add(Wallet wallet) => walletDbContext.Wallet.Add(wallet);

    public async Task<Wallet?> GetByIdAsync(Guid walletId, CancellationToken cancellationToken)
    {
        return await walletDbContext.Wallet.FirstOrDefaultAsync(w => w.Id == walletId, cancellationToken: cancellationToken);

    }

    public async Task<Wallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await walletDbContext.Wallet.FirstOrDefaultAsync(w => w.UserId == userId, cancellationToken: cancellationToken);
    }
}
