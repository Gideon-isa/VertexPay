using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Modules.Wallets.Application.Abstractions.Queries;
using VertexPay.Modules.Wallets.Domain.Errors;

namespace VertexPay.Modules.Wallets.Application.GetWallet;

public sealed class GetWalletsHandler(IWalletQuery walletQuery)
{
    public async Task<Result<List<WalletResponse>>> HandleAsync(GetWalletsQuery query)
    {
        if (query.VertexExecutionContext is not AdminContext)
        {
            return Result.Failure<List<WalletResponse>>(new DomainError("401", "Not Authorized", ErrorType.Failure));
        }
        IEnumerable<WalletResponse> wallets = await walletQuery.GetWalletsAsync(query);
        return wallets.ToList();
    }
}
