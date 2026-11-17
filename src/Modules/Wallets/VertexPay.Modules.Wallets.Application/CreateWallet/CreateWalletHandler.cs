using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Application.Exceptions;
using VertexPay.Common.Domain;
using VertexPay.Common.Messages.Users;
using VertexPay.Modules.Wallets.Application.Abstractions.Data;
using VertexPay.Modules.Wallets.Application.Abstractions.Queries;
using VertexPay.Modules.Wallets.Application.GetWallet;
using VertexPay.Modules.Wallets.Domain;
using VertexPay.Modules.Wallets.Domain.Entities;
using Wolverine.Attributes;

namespace VertexPay.Modules.Wallets.Application.CreateWallet;

/// <summary>
/// Create handler is triggered from the IdempotencyHandler's decorated handle method.
/// </summary>
/// <param name="walletRepository"></param>
/// <param name="walletQuery"></param>
/// <param name="unitOfWork"></param>
[WolverineIgnore]
public sealed class CreateWalletHandler(IWalletRepository walletRepository, IWalletQuery walletQuery, IUnitOfWork unitOfWork) : IntegrationEventHandler<UserRegisteredIntegrationEvent>
{
    public override async Task Handle(UserRegisteredIntegrationEvent cmd, CancellationToken cancellationToken = default)
    {
        WalletResponse? existing = await walletQuery.GetByUserIdAsync(cmd.UserId);
        if (existing is not null)
        {
            // Not a failure — creating a wallet for a user who already has one
            // should be a no-op, not an error, given at-least-once delivery semantics.
            return ;
        }

        Result<Wallet> walletResult = Wallet.Create(cmd.UserId);
        
        if (walletResult.IsFailure)
        {
            throw new VertexPayException("create wallet");
        }

        walletRepository.Add(walletResult.Value);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

}
