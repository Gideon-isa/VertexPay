using VertexPay.Common.Domain;

namespace VertexPay.Modules.Users.Domain.Users.ValueObjects;

public sealed class Address
{
    public string State { get; private set; }
    public string LGA { get; private set; }
    public string Area { get; private set; }
    public string? Landmark { get; private set; }
    public string AddressDetails { get; private set; }
    public int PostalCode { get; private set; }

    public Address() { }


    public static Result<Address> Create(
        string state,
        string lga,
        string area,
        string addressDetails,
        int postalCode,
        string? landMark = default)
    {
        if (string.IsNullOrWhiteSpace(state))
        {
            return Result.Failure<Address>(
                new DomainError("400", $"{state} cannot be null",
                ErrorType.Validation));
        }
        
        if (postalCode <= 0)
        {
            return Result.Failure<Address>(
                new DomainError("400", $"{postalCode} cannot be 0",
                ErrorType.Validation));
        }

        if (string.IsNullOrWhiteSpace(lga))
        {
            return Result.Failure<Address>(
                new DomainError("400", $"{lga} cannot be null",
                ErrorType.Validation));
        }

        if (string.IsNullOrWhiteSpace(state))
        {
            return Result.Failure<Address>(
                new DomainError("400", $"{area} cannot be null",
                ErrorType.Validation));
        }

        if (string.IsNullOrWhiteSpace(state))
        {
            return Result.Failure<Address>(
                new DomainError("400", $"{addressDetails} cannot be null",
                ErrorType.Validation));
        }

        string normalizedState = state.Trim().ToLowerInvariant();
        string normalizedLga = lga.Trim().ToLowerInvariant();
        string normalizedArea = area.Trim().ToLowerInvariant();
        string normalizedAddressDetails = addressDetails.Trim().ToLowerInvariant();

        return new Address
        {
            State = normalizedState,
            LGA = normalizedLga,
            Area = normalizedArea,
            Landmark = landMark,
            AddressDetails = normalizedAddressDetails
        };

    }
}
