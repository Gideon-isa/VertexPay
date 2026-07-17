namespace VertexPay.Common.Infrastructure.Authorization;


/// <summary>
/// Answers "who is actually responsible for this action?" for every write operation
/// in the system. A discriminated union via abstract record — pattern matching at
/// the call site replaces role-string checks scattered across handlers.
/// </summary>
public abstract record ExecutionContext;


/// <summary>
/// An authenticated end user acting on their own behalf. UserId comes from the
/// validated JWT's subject claim — never trust a UserId supplied any other way.
/// </summary>
public sealed record UserContext(Guid UserId) : ExecutionContext;


/// <summary>
/// An automated process — never a human, never traceable to a specific request.
/// SystemJob identifies WHICH automated process, for audit purposes.
/// </summary>
public sealed record SystemContext(SystemJob Job) : ExecutionContext;

public enum SystemJob
{
    ReconciliationJob,
    RetryQueue,
    WebhookHandler,
    RefundAutoTrigger,
    HealthCheckJob
}
