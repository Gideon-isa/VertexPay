using VertexPay.Common.Domain;

namespace VertexPay.Modules.Transactions.Domain.ValueObjects;

public sealed class IdempotencyKey
{
    private IdempotencyKey(string value) => Value = value;

    public string Value { get; }

    public static Result<IdempotencyKey> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result.Failure<IdempotencyKey>(new DomainError("400", "idempotency key is required", ErrorType.Failure));
        }

        return new IdempotencyKey(value.Trim());
    }

    public override string ToString() => Value;
}
