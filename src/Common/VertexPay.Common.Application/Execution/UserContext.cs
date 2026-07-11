namespace VertexPay.Common.Application.Execution;

public record UserContext(string UserId, int KycTier) : VertexExecutionContext;
