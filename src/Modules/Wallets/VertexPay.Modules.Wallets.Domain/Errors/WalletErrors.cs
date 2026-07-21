using VertexPay.Common.Domain;

namespace VertexPay.Modules.Wallets.Domain.Errors;

public static class WalletErrors
{
    public static DomainError UsersCannotFreezeOwnWallet => new("400", "user cannot freeze owns wallet", ErrorType.Failure);
    public static DomainError UsersCannotUnFreezeOwnWallet => new("400", "user cannot unfreeze owns wallet", ErrorType.Failure);

    public static DomainError UsersCannotCloseOwnWallet { get; set; }

    public static DomainError NotFound(Guid walletId) => new("400", $"wallet id {walletId} cannot be found", ErrorType.NotFound);

    public static DomainError InvalidCurrency(string currency) => new("400", $"invalid currency: {currency}", ErrorType.Failure);
}
