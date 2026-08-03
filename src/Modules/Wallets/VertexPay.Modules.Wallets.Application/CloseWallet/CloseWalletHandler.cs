using VertexPay.Common.Application.Exceptions;
using VertexPay.Common.Application.ExecutionContext;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Common.Messages.Ledger;
using VertexPay.Modules.Wallets.Application.Abstractions.Data;
using VertexPay.Modules.Wallets.Domain;
using VertexPay.Modules.Wallets.Domain.Entities;
using VertexPay.Modules.Wallets.Domain.Errors;
using Wolverine;

namespace VertexPay.Modules.Wallets.Application.CloseWallet;

public sealed class CloseWalletHandler(IWalletRepository walletRepository, IMessageBus messageBus, IUnitOfWork unitOfWork)
{
    public async Task<Result<string>> Handle(CloseWalletCommand cmd, CancellationToken cancelToken)
    {
        Wallet? wallet = await walletRepository.GetByIdAsync(cmd.WalletId, cancelToken);

        if (wallet is null)
        {
            return Result.Failure<string>(WalletErrors.NotFound(cmd.WalletId));
        }

        Result validationResult = ValidateUser(cmd.ExecutionContext, wallet);
        if (validationResult.IsFailure)
        {
            return Result.Failure<string>(validationResult.Error);
        }

        Result<GetWalletBalanceResponse> walletResponse = await messageBus
            .InvokeAsync<Result<GetWalletBalanceResponse>>(new GetWalletBalanceQuery(cmd.WalletId, cmd.Currency.ToString()), cancelToken);
        
        if (walletResponse.IsFailure)
        {
            return Result.Failure<string>(walletResponse.Error);
        }

        Result<Money> currentBalanceResult = Money.Create(walletResponse.Value.Amount, Enum.Parse<Currency>(walletResponse.Value.Currency));

        if (currentBalanceResult.IsFailure)
        {
            return Result.Failure<string>(currentBalanceResult.Error);
        }

        Result result = wallet.Close(currentBalanceResult.Value, cmd.ReasonType, cmd.Description);
        if (result.IsFailure)
        {
            return Result.Failure<string>(result.Error);
        }
        await unitOfWork.SaveChangesAsync(cancelToken);
        return Result.Success<string>("account successfully closed");
    }

    #region Private Methods

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
    private static Result ValidateUser(VertexExecutionContext executionContext, Wallet wallet)
    {
        bool isUser = executionContext is UserContext;
        Guid userId = UserExecutionContext.GetLoginUserId(executionContext);
        if (!(isUser && userId == wallet.UserId))
        {
            return Result.Failure(new DomainError("400", $"You are not authorized to close this account", ErrorType.Failure));
        }

        return Result.Success();
    }
    #endregion
}
