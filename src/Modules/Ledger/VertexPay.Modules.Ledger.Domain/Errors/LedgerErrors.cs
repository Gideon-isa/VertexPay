using System.Security.Cryptography.X509Certificates;
using VertexPay.Common.Domain;

namespace VertexPay.Modules.Ledger.Domain.Errors;

public static class LedgerErrors
{
    public static DomainError InvalidCurrency(string currency) => new("400", $"invalid currency: {currency}", ErrorType.Failure);

    public static DomainError InvalidUtilityType(string utility) => new("400", $"invalid utility type: {utility}", ErrorType.Failure);

    public static DomainError RefundAlreadyPosted(Guid transactionId) => new("409", $"Ledger.RefundAlreadyPosted A refund has already been posted for transaction '{transactionId}'.", ErrorType.Conflict);

}
