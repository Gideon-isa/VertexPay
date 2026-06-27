using VertexPay.Common.Domain;

namespace VertexPay.Modules.UtilityVending.Domain.Entities;

public sealed class FulfillmentResult
{
    private FulfillmentResult(string reference, string? token, string? activationCode, string rawPayload)
    {
        Reference = reference;
        Token = token;
        ActivationCode = activationCode;
        RawPayload = rawPayload;
    }

    public string Reference { get; }

    public string? Token { get; }

    public string? ActivationCode { get; }

    public string RawPayload { get; }

    public static Result<FulfillmentResult> Create(string reference, string rawPayload, string? token = null, string? activationCode = null)
    {
        if (string.IsNullOrWhiteSpace(reference))
        {
            return Result.Failure<FulfillmentResult>(new DomainError("400", "Fulfillment.ReferenceRequired. A provider reference is required to record a fulfillment result.", ErrorType.Failure));
        }

        return new FulfillmentResult(reference, token, activationCode, rawPayload ?? string.Empty);
    }
}
