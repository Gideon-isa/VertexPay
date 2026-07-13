using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Ledger.Application.PostVendingTransaction;

public sealed record PostVendingTransactionCommand(
    Guid BusinessTransactionId,
    Guid WalletId,
    Guid ProviderId,
    string UtilityType,
    decimal GrossAmount,
    string Currency);
