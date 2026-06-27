using System;
using System.Collections.Generic;
using System.Text;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Ledger.Domain.Entities;

namespace VertexPay.Modules.Ledger.Domain.DomainEvents;

public sealed class LedgerTransactionPostedDomainEvent(
    Guid LedgerTransactionId,
    Guid BusinessTransactionId,
    LedgerAccountReference DebitAccount,
    LedgerAccountReference CreditAccount,
    Money Amount) : DomainEvent
{
    public Guid LedgerTransactionId { get; set; } = LedgerTransactionId;

    public Guid BusinessTransactionId { get; set; } = BusinessTransactionId;

    public LedgerAccountReference DebitAccount { get; set; } = DebitAccount;

    public LedgerAccountReference CreditAccount { get; set; } = CreditAccount;

    public Money Amount { get; set; } = Amount;

}
