using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Transactions.Application.PurchaseAirtime;

public sealed record PurchaseAirtimeCommand(VertexExecutionContext VertexExecutionContext, decimal Amount, Currency Currency, string IdempotencyKey, Guid ProviderId, string PhoneNumber);
