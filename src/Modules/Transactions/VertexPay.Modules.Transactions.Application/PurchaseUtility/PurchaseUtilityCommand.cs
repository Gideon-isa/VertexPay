using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Transactions.Application.MarkTransactionPaid;

namespace VertexPay.Modules.Transactions.Application.PurchaseUtility;

public sealed record PurchaseUtilityCommand(
    VertexExecutionContext VertexExecutionContext,
    Guid ProviderId,
    UtilityType UtilityType,
    string RecipientReference,
    string? AdditionalDetail,
    decimal Amount,
    Currency Currency,
    string IdempotencyKey);

   

