using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Payments.Application.InitiatePayment;

public sealed record InitiatePaymentCommand(Guid TransactionId, decimal Amount, Currency Currency, string CustomerReference);

