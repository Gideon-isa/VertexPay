namespace VertexPay.Modules.Transactions.Infrastructure.Outbox;

internal sealed record OutboxMessageResponse(Guid Id, string Content);

