namespace VertexPay.Common.Domain.ValueObjects;

/// <summary>
/// The categories of utility fulfillment the platform supports (PRD §4.6). Shared
/// between Providers (a Provider serves one of these) and Fulfillment (a
/// FulfillmentRecord is one of these).
/// </summary>
public enum UtilityType
{
    Airtime = 1,
    Electricity = 2,
    CableTv = 3
}
