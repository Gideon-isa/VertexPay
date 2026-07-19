using VertexPay.Common.Domain;
using VertexPay.Modules.Wallets.Application.Abstractions.Queries;
using VertexPay.Modules.Wallets.Domain.Errors;

namespace VertexPay.Modules.Wallets.Application.GetWallet;

public sealed class GetWalletHandler(IWalletQuery walletQuery)
{
    public async Task<Result<WalletResponse>> HandleAsync(GetWalletQuery query)
    {
        WalletResponse wallet = await walletQuery.GetByIdAsync(query.Id);
        if (wallet is null)
        {
            return Result.Failure<WalletResponse>(WalletErrors.NotFound(query.Id));
        }
        return wallet;
    }
}
