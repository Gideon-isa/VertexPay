namespace VertexPay.Common.Domain.Authorization;

/// <summary>
/// An authenticated end user acting on their own behalf. UserId comes from the
/// validated JWT's subject claim — never trust a UserId supplied any other way.
/// </summary>
public record UserContext(string UserId, int KycTier) : VertexExecutionContext;
