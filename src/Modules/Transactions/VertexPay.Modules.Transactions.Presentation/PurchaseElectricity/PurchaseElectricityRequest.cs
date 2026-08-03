using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Transactions.Presentation.PurchaseElectricity;

internal sealed record PurchaseElectricityRequest(
    VertexExecutionContext VertexExecutionContext,
    Guid ProviderId,
    string PhoneNumber,
    decimal Amount,
    Currency Currency,
    string IdempotencyKey,
    string MeterNumber);
