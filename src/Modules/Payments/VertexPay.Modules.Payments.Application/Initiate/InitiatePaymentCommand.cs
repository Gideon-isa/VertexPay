using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Payments.Domain.Enum;

namespace VertexPay.Modules.Payments.Application.Initiate;

public sealed record InitiatePaymentCommand(Guid TransactionId, decimal Amount, Currency Currency, string CustomerReference, PaymentProvider PaymentProvider);

