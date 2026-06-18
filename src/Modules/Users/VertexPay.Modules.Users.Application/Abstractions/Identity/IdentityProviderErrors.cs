using VertexPay.Common.Domain;

namespace VertexPay.Modules.Users.Application.Abstractions.Identity;

public static class IdentityProviderErrors
{
    public static readonly DomainError EmailIsNotUnique = DomainError.Conflict(
        "Identity.EmailIsNotUnique", 
        "The specified email is not unique.");
}

