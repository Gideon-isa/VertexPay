using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Ledger;

/// <summary>
/// Published by the Ledger module after successfully posting both the funding
/// and commission LedgerTransactions for a vending purchase. Transactions module
/// subscribes to this to move the transaction from Processing → Completed.
/// </summary>
public sealed record VendingLedgerPosted(Guid TransactionId, DateTimeOffset PostedAt) : IntegrationEvent;
