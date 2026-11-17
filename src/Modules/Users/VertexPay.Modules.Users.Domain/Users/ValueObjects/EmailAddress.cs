using VertexPay.Common.Domain;

namespace VertexPay.Modules.Users.Domain.Users.ValueObjects;

public sealed record EmailAddress
{
    public string Value { get; }

    private EmailAddress(string value)
    {
        Value = value;
    }

    public static Result<EmailAddress> Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Result.Failure<EmailAddress>(
                new DomainError("400", "Invalid email format.",
                ErrorType.Validation));
        }

        string normalized = email.Trim().ToLowerInvariant();

        if (!normalized.Contains('@'))
        {
            return Result.Failure<EmailAddress>(
                new DomainError("400", "Invalid email format.",
                ErrorType.Validation));
        }

        return new EmailAddress(email);
    }

}
