namespace VertexPay.Common.Messages.Users;

public sealed record GetUserIdQuery(Guid TransactionId, CancellationToken CancellationToken = default);
