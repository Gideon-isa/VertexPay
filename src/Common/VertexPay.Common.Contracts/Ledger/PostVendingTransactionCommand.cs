using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Common.Messages.Ledger;

public sealed record PostVendingTransactionCommand(
    Guid BusinessTransactionId,
    Guid WalletId,
    Guid ProviderId,
    string UtilityType,
    decimal GrossAmount,
    string Currency);
