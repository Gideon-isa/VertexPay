namespace VertexPay.Common.Domain.Authorization;

/// <summary>
/// An automated process — never a human, never traceable to a specific request.
/// SystemJob identifies WHICH automated process, for audit purposes.
/// </summary>
public record SystemContext(SystemJob Job) : VertexExecutionContext;
