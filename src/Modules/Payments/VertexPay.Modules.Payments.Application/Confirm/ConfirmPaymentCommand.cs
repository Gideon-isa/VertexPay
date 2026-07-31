using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Payments.Application.Abstractions.Queries;

namespace VertexPay.Modules.Payments.Application.Confirm;

public sealed record ConfirmPaymentCommand(

    string ProviderReference,
    decimal ConfirmedAmount,
    Currency Currency,
    string WebhookPayloadHash);
