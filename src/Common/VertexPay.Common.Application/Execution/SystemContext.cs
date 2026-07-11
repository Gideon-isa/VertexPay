namespace VertexPay.Common.Application.Execution;

public record SystemContext(SystemJob Job) : VertexExecutionContext;
