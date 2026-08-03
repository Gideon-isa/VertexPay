using VertexPay.Common.Domain;
using VertexPay.Modules.Transactions.Domain.Enum;

namespace VertexPay.Modules.Transactions.Domain.Errors;

public static class TransactionErrors
{
    public static DomainError InvalidCurrency(string currency)
    {
        throw new NotImplementedException();
    }

    public static DomainError NotFound(Guid transactionId)
    {
        throw new NotImplementedException();
    }

    public static DomainError WalletNotFoundForUser(Guid userId)
    {
        throw new NotImplementedException();
    }

    internal static DomainError FulfilmentNotApplicable(TransactionType type)
    {
        throw new NotImplementedException();
    }
}
