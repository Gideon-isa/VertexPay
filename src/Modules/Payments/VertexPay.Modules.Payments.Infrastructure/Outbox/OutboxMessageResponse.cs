namespace VertexPay.Modules.Payments.Infrastructure.Outbox;

internal sealed record OutboxMessageResponse(Guid Id, string Content);

