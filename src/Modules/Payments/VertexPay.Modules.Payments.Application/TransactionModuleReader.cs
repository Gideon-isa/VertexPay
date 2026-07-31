using VertexPay.Common.Domain;
using VertexPay.Common.Messages.Transactions;
using VertexPay.Common.Messages.Users;
using VertexPay.Modules.Payments.Domain.Abstractions;
using Wolverine;

namespace VertexPay.Modules.Payments.Application;

internal sealed class TransactionModuleReader(IMessageBus messageBus) : ITransactionUserReader
{
    public async Task<Result<Guid>> GetUserIdAsync(Guid transactionId, CancellationToken cancelToken)
    {
        return await messageBus.InvokeAsync<Result<Guid>>(new GetUserIdQuery(transactionId, cancelToken));
    }
}
