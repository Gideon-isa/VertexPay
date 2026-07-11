using VertexPay.Common.Application.Execution;
using VertexPay.Common.Domain;
using VertexPay.Modules.Wallets.Domain;
using VertexPay.Modules.Wallets.Domain.Entities;
using VertexPay.Modules.Wallets.Domain.Errors;


namespace VertexPay.Modules.Wallets.Application.FreezeWallet;

public sealed class FreezeWalletHandler
{
    private readonly IWalletRepository _walletRepository;

    public FreezeWalletHandler(IWalletRepository walletRepository)
    {
        _walletRepository = walletRepository;
    }
    
    public async Task<Result> Handle(FreezeWalletCommand cmd, CancellationToken token)
    {
        if (cmd.Initaitor is UserContext)
        {
            return Result.Failure(WalletErrors.UsersCannotFreezeOwnWallet);
        }

        Wallet? wallet = await _walletRepository.GetByUserIdAsync(cmd.WalletId, token);
        if (wallet is null)
        {
            return Result.Failure(WalletErrors.NotFound(cmd.WalletId));
        }

        Result result = wallet.Freeze(cmd.Reason);
        if (result.IsFailure)
        {
            return result;
        }

        await _walletRepository.AddAsync(wallet, token);
        return Result.Success();
    }
}
