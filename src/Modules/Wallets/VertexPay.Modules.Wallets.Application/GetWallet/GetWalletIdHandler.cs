using VertexPay.Common.Domain;
using VertexPay.Common.Messages.Wallets;
using VertexPay.Modules.Wallets.Application.Abstractions.Queries;

namespace VertexPay.Modules.Wallets.Application.GetWallet;

public sealed class GetWalletIdHandler(IWalletQuery walletQuery)
{
    public async Task<Result<Guid?>> HandleAsync(GetWalletIdQuery walletIdQuery)
    {
        Guid walletId = await walletQuery.GetWalletIdAsync(walletIdQuery.UserId);
        return walletId == Guid.Empty 
            ? Result.Success<Guid?>(walletId) 
            : Result.Failure<Guid?>(new DomainError("400", "no walletId retrieved", ErrorType.Failure));
    }
}
