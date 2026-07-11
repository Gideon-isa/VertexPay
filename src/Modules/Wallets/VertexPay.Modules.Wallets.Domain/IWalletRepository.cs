using VertexPay.Modules.Wallets.Domain.Entities;

namespace VertexPay.Modules.Wallets.Domain;

public interface IWalletRepository
{
    Task<Wallet?> GetByIdAsync(Guid walletId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Used both to fetch a user's wallet and to enforce "one wallet per user" before
    /// calling Wallet.Create — check this exists in the handler and return
    /// WalletErrors.AlreadyExistsForUser if it does.
    /// </summary>
    Task<Wallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(Wallet wallet, CancellationToken cancellationToken = default);
}
