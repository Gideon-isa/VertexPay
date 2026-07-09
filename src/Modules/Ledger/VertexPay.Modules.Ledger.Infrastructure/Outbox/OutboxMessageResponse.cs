namespace VertexPay.Modules.Ledger.Infrastructure.Outbox;

internal sealed partial class ProcessOutboxJob
{
    internal sealed record OutboxMessageResponse(Guid Id, string Content);
}
