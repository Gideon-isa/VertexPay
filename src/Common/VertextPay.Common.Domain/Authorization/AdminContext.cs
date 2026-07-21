namespace VertexPay.Common.Domain.Authorization;

public record AdminContext(Guid AdminId, string UserName,string? Reason = null) : VertexExecutionContext;
