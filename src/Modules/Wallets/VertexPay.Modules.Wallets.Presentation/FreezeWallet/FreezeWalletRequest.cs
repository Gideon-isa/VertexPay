using VertexPay.Modules.Wallets.Domain.Entities;

namespace VertexPay.Modules.Wallets.Presentation.FreezeWallet;

internal sealed record FreezeWalletRequest(FreezeReasonType FreezeReason, string Details);
