namespace VertexPay.Common.Domain.Authorization;


/// <summary>
/// Answers "who is actually responsible for this action?" for every write operation
/// in the system. A discriminated union via abstract record — pattern matching at
/// the call site replaces role-string checks scattered across handlers.
/// </summary>
public abstract record VertexExecutionContext;
