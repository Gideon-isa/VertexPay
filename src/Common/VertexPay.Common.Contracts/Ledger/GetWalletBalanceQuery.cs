using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Ledger;

public sealed record GetWalletBalanceQuery(Guid WalletId, string Currency) : IntegrationEvent; 
