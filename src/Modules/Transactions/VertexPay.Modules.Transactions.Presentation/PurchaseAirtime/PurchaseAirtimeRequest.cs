using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Transactions.Presentation.PurchaseAirtime;

public sealed record PurchaseAirtimeRequest(
    Guid ProviderId, string PhoneNumber, decimal Amount, Currency Currency, string IdempotencyKey);
