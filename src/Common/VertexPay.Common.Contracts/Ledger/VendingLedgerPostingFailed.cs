using VertexPay.Common.Domain.EventBus;

namespace VertexPay.Common.Messages.Ledger;

/// <summary>
/// Published by the Ledger module when the vending ledger posting fails —
/// e.g. no active commission policy found, invalid wallet, or a domain
/// invariant violation inside LedgerTransaction.Create.
/// Transactions module subscribes to this to move the transaction → Failed
/// and trigger the reconciliation/refund path.
/// </summary>
public sealed record VendingLedgerPostingFailed(Guid TransactionId, string ErrorCode, string ErrorDescription, DateTimeOffset PostedAt) : IntegrationEvent;
