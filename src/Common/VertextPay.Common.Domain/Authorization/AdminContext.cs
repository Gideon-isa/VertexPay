namespace VertexPay.Common.Domain.Authorization;

public record AdminContext(string AdminId, string? Reason = null) : VertexExecutionContext;
