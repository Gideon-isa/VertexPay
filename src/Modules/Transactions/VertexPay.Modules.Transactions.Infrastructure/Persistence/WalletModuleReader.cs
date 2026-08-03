using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Abstractions;
using VertexPay.Common.Messages.Wallets;
using Wolverine;

namespace VertexPay.Modules.Transactions.Infrastructure.Persistence;

internal sealed class WalletModuleReader(IMessageBus messageBus) : IWalletIdReader
{
    public async Task<Result<Guid>> GetWalletIdByUserIdAsync(Guid userId, CancellationToken cancelToken)
    {
        return await messageBus.InvokeAsync<Result<Guid>>(new GetWalletIdQuery(userId, cancelToken));
    }
}
