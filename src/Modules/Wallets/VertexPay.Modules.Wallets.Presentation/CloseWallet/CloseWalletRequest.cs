using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Wallets.Domain.Entities;

namespace VertexPay.Modules.Wallets.Presentation.CloseWallet;

internal sealed record CloseWalletRequest(ClosureReasonType ClosureReasonType, string? ClosureReason, Currency Currency);
