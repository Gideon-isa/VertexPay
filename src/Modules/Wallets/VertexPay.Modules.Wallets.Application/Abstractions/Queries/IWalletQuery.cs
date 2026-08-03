using VertexPay.Modules.Wallets.Application.GetWallet;
using VertexPay.Modules.Wallets.Domain.Entities;

namespace VertexPay.Modules.Wallets.Application.Abstractions.Queries;

public interface IWalletQuery
{
    Task<WalletResponse?> GetByIdAsync(Guid walletId);

    /// <summary>
    /// Used both to fetch a user's wallet and to enforce "one wallet per user" before
    /// calling Wallet.Create — check this exists in the handler and return
    /// WalletErrors.AlreadyExistsForUser if it does.
    /// </summary>
    Task<WalletResponse?> GetByUserIdAsync(Guid userId);

    Task<IEnumerable<WalletResponse>> GetWalletsAsync();

    Task<Guid> GetWalletIdAsync(Guid userId);
}
