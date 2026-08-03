using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Transactions.Application.PurchaseUtility;

namespace VertexPay.Modules.Transactions.Application.PurchaseAirtime;

public sealed class PurchaseAirtimeHandler(PurchaseUtilityHandler utilityHandler)
{
    public async Task<Result> Handle(PurchaseAirtimeCommand cmd, CancellationToken cancelToken)
    {
        var utiltityCommand = 
            new PurchaseUtilityCommand(cmd.VertexExecutionContext, cmd.ProviderId, UtilityType.Airtime, cmd.PhoneNumber, null, cmd.Amount, cmd.Currency, cmd.IdempotencyKey);
            

        return await utilityHandler.HandleAsync(utiltityCommand, cancelToken);

    }
}
