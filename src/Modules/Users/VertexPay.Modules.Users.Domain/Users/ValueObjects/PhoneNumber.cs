using VertexPay.Common.Domain;

namespace VertexPay.Modules.Users.Domain.Users.ValueObjects;

public sealed record PhoneNumber
{
    public string Value { get; }

    private PhoneNumber(string value)
    {
        Value = value;
    }

    public static Result<PhoneNumber> Create(string value)
    {

        if (string.IsNullOrWhiteSpace(value))
        {
            return Result.Failure<PhoneNumber>(
                new DomainError("400", "Phone number is required.", ErrorType.Validation));
        }

        return new PhoneNumber(value.Trim());
    }

}
