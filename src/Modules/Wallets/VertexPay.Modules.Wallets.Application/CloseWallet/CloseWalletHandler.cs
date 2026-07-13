using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Common.Messages.Ledger;
using VertexPay.Modules.Wallets.Application.Abstractions.Data;
using VertexPay.Modules.Wallets.Domain;
using VertexPay.Modules.Wallets.Domain.Entities;
using VertexPay.Modules.Wallets.Domain.Errors;
using Wolverine;

namespace VertexPay.Modules.Wallets.Application.CloseWallet;

public sealed class CloseWalletHandler
{
    private readonly IWalletRepository _walletRepository;
    private readonly IMessageBus _messageBus;
    private readonly IUnitOfWork _unitOfWork;

    public CloseWalletHandler(IWalletRepository walletRepository, IMessageBus messageBus, IUnitOfWork unitOfWork)
    {
        _walletRepository = walletRepository;
        _messageBus = messageBus;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CloseWalletCommand cmd, CancellationToken token)
    {
        Wallet? wallet = await _walletRepository.GetByIdAsync(cmd.WalletId, token);
        if (wallet is null)
        {
            return Result.Failure(WalletErrors.NotFound(cmd.WalletId));
        }

        Result<GetWalletBalanceResponse> walletResponse = await _messageBus
            .InvokeAsync<Result<GetWalletBalanceResponse>>(new GetWalletBalanceQuery(cmd.WalletId, cmd.Currency));
        
        if (walletResponse.IsFailure)
        {
            return walletResponse;
        }

        Result<Money> currentBalance = Money.Create(walletResponse.Value.Amount, Enum.Parse<Currency>(walletResponse.Value.Currency));

        if (currentBalance.IsFailure)
        {
            return currentBalance;
        }

        Result result = wallet.Close(currentBalance.Value);
        if (result.IsFailure)
        {
            return result;
        }
        await _unitOfWork.SaveChangesAsync(token);
        return Result.Success();
    }
}
