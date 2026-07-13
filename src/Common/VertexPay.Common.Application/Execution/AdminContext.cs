namespace VertexPay.Common.Application.Execution;

public record AdminContext(string AdminId, string? Reason = null) : VertexExecutionContext;
