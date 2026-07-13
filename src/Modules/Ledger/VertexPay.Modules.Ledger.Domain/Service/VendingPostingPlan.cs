using VertexPay.Modules.Ledger.Domain.Entities;

namespace VertexPay.Modules.Ledger.Domain.Service;

/// <summary>
/// The output of planning — one or two LedgerTransactions ready to be persisted
/// together. Not an entity, not persisted on its own; just a carrier between the
/// domain service and the application handler.
/// </summary>
public sealed record VendingPostingPlan(
    LedgerTransaction FundingTransaction, 
    LedgerTransaction? CommissionTransaction);
