using VertexPay.Common.Domain;
using VertexPay.Modules.Wallets.Domain;
using VertexPay.Modules.Wallets.Domain.Entities;

namespace VertexPay.Modules.Wallets.Application.CreateWallet;

public sealed class CreateWalletHandler
{
    private readonly IWalletRepository _walletRepository;

    public CreateWalletHandler(IWalletRepository walletRepository)
    {
        _walletRepository = walletRepository;
    }

    public async Task<Result<Guid>> Handle(CreateWalletCommand cmd, CancellationToken cancellationToken)
    {
        Wallet? existing = await _walletRepository.GetByUserIdAsync(cmd.UserId, cancellationToken);
        if (existing is not null)
        {
            // Not a failure — creating a wallet for a user who already has one
            // should be a no-op, not an error, given at-least-once delivery semantics.
            return Result.Success(existing.Id);
        }

        Result<Wallet> walletResult = Wallet.Create(cmd.UserId);
        if (walletResult.IsFailure)
        {
            return Result.Failure<Guid>(walletResult.Error);
        }

        await _walletRepository.AddAsync(walletResult.Value, cancellationToken);
        return Result.Success(walletResult.Value.Id);
    }
}
