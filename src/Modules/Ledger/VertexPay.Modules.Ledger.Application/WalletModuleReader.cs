using VertexPay.Common.Domain;
using VertexPay.Common.Messages.Wallets;
using VertexPay.Modules.Ledger.Domain.Abstractions;
using Wolverine;

namespace VertexPay.Modules.Ledger.Application;

internal sealed class WalletModuleReader(IMessageBus messageBus) : IWalletIdReader
{
    public async Task<Result<Guid>> GetWalletIdByUserIdAsync(Guid userId, CancellationToken cancelToken)
    {
        return await messageBus.InvokeAsync<Result<Guid>>(new GetWalletIdQuery(userId, cancelToken));
    }
}
