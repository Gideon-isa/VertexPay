using VertexPay.Common.Domain;
using VertexPay.Modules.Ledger.Domain.Entities;
using VertexPay.Modules.Ledger.Domain.Errors;
using VertexPay.Modules.Ledger.Domain.Repositories;

namespace VertexPay.Modules.Ledger.Application.PostRefund;

public sealed class PostRefundHandler
{
    private readonly ILedgerRepository _ledgerRepository;

    public PostRefundHandler(ILedgerRepository ledgerRepository)
    {
        _ledgerRepository = ledgerRepository;
    }

    public async Task<Result> Handle(PostRefundCommand cmd, CancellationToken cancellationToken)
    {
        IReadOnlyList<LedgerTransaction> transactions = await _ledgerRepository.GetByBusinessTransactionIdAsync(
            cmd.OriginalBusinessTransactionId, cancellationToken);

        var fundingTransactions = transactions
            .Where(t => t.ReversesLedgerTransactionId is null)
            .ToList();

        if (!fundingTransactions.Any())
        {
            return Result.Failure(LedgerErrors.RefundAlreadyPosted(cmd.OriginalBusinessTransactionId));
        }

        var reversals = new List<LedgerTransaction>();
        foreach (LedgerTransaction transaction in fundingTransactions)
        {
            Result<LedgerTransaction> reversalResult = LedgerTransaction.Reverse(transaction, cmd.RefundBusinessTransactionId);

            if (reversalResult.IsFailure)
            {
                return Result.Failure(reversalResult.Error);
            }
            reversals.Add(transaction);
        }
        await _ledgerRepository.AddRangeAsync(reversals, cancellationToken);
        return Result.Success();
    }
}


