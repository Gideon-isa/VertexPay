using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Modules.Wallets.Application.Abstractions.Data;
using VertexPay.Modules.Wallets.Domain;
using VertexPay.Modules.Wallets.Domain.Entities;
using VertexPay.Modules.Wallets.Domain.Errors;


namespace VertexPay.Modules.Wallets.Application.FreezeWallet;

public sealed class FreezeWalletHandler(IWalletRepository walletRepository, IUnitOfWork unitOfWork)
{
    
    public async Task<Result> Handle(FreezeWalletCommand cmd, CancellationToken cancelToken)
    {
        if (cmd.Initaitor is UserContext)
        {
            return Result.Failure(WalletErrors.UsersCannotFreezeOwnWallet);
        }

        Wallet? wallet = await walletRepository.GetByIdAsync(cmd.WalletId, cancelToken);
        if (wallet is null)
        {
            return Result.Failure(WalletErrors.NotFound(cmd.WalletId));
        }

        Result result = wallet.Freeze(cmd.ReasonDetails, cmd.ReasonType);
        if (result.IsFailure)
        {
            return result;
        }

        await unitOfWork.SaveChangesAsync(cancelToken);
        return Result.Success();
    }
}
