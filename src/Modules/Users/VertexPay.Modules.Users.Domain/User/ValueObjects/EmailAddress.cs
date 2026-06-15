using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Error;

namespace VertexPay.Modules.Users.Domain.User.ValueObjects;

public sealed class EmailAddress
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
