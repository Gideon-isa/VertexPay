namespace VertexPay.Common.Domain.ValueObjects;

/// <summary>
/// An immutable monetary amount in a specific currency. Never negative — a negative
/// "amount" has no meaning here; direction (credit/debit) is expressed by the caller
/// (e.g. LedgerEntry.Type), not by the sign of Money.Amount.
///
/// Implemented as a record for free structural equality. If your shared kernel already
/// has a ValueObject base class (e.g. for EF Core owned-type conventions), this can be
/// adapted to inherit from it — EF Core maps records as owned types just as well.
/// </summary>
public sealed record Money
{
    private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; }

    public Currency Currency { get; }

    public bool IsZero => Amount == 0m;

    public static Result<Money> Create(decimal amount, Currency currency)
    {
        if (amount < 0)
        {
            return Result.Failure<Money>(new DomainError("404", "Amount cannot be negative.", ErrorType.Failure));
        }

        return new Money(amount, currency);
    }

    public static Money Zero(Currency currency) => new(0m, currency);

    public Result<Money> Add(Money other)
    {
        if (Currency != other.Currency)
        {
            return Result.Failure<Money>(new DomainError("404", "Currencies do not match.", ErrorType.Failure));
        }

        return new Money(Amount + other.Amount, Currency);
    }

    public Result<Money> Subtract(Money other)
    {
        if (Currency != other.Currency)
        {
            return Result.Failure<Money>(new DomainError("404", "Currencies do not match.", ErrorType.Failure));
        }

        decimal result = Amount - other.Amount;

        if (result < 0)
        {
            return Result.Failure<Money>(new DomainError("404", "The resulting amount cannot be negative.", ErrorType.Failure));
        }

        return new Money(result, Currency);
    }

    public bool IsGreaterThanOrEqualTo(Money other)
    {
        return Currency == other.Currency && Amount >= other.Amount;
    }

    public static implicit operator decimal(Money money) => money.Amount;

    public override string ToString() => $"{Amount:N2} {Currency}";
}


