using VertexPay.Common.Domain.ValueObjects;

namespace VertexPay.Modules.Payments.Application.Fail;

public sealed record FailPaymentCommand(string ProviderReference, string Reason, string WebhookPayloadHash);
