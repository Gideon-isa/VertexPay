using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Error;

namespace VertexPay.Modules.Users.Domain.User.ValueObjects;

public sealed class FullName
{
    public string FirstName { get; }
    public string MiddleName { get; }
    public string LastName { get; }

    private FullName(string firstName, string middleName, string lastName)
    {
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
    }

    public static Result<FullName> Create(string firstName, string middleName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            return Result.Failure<FullName>(
                new DomainError("400", "first name cannot be null",
                ErrorType.Validation));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            return Result.Failure<FullName>(
                new DomainError("400", "lastName cannot be null",
                ErrorType.Validation));
        }

        if (string.IsNullOrWhiteSpace(middleName))
        {
            return Result.Failure<FullName>(
                new DomainError("400", "middleName cannot be null",
                ErrorType.Validation));
        }

        return new FullName(firstName.Trim(), middleName, lastName.Trim());
    }

}
