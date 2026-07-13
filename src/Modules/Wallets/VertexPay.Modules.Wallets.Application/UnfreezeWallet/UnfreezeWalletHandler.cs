using VertexPay.Common.Application.Execution;
using VertexPay.Common.Domain;
using VertexPay.Modules.Wallets.Domain;
using VertexPay.Modules.Wallets.Domain.Entities;
using VertexPay.Modules.Wallets.Domain.Errors;

namespace VertexPay.Modules.Wallets.Application.UnfreezeWallet;

public sealed class UnfreezeWalletHandler
{
    private readonly IWalletRepository _walletRepository;

    public UnfreezeWalletHandler(IWalletRepository walletRepository)
    {
        _walletRepository = walletRepository;
    }

    public async Task<Result> Handle(UnfreezeWalletCommand cmd, CancellationToken token)
    {
        if (cmd.Initiator is UserContext)
        {
            return Result.Failure(WalletErrors.UsersCannotUnFreezeOwnWallet);
        }

        Wallet? wallet = await _walletRepository.GetByIdAsync(cmd.WalletId, token);
        if (wallet is null)
        {
            return Result.Failure(WalletErrors.NotFound(cmd.WalletId));
        }

        Result result = wallet.Unfreeze();
        if (result.IsFailure)
        {
            return result;
        }

        await _walletRepository.AddAsync(wallet, token);
        return Result.Success();
    }
}
