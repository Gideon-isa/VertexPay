namespace VertexPay.Modules.UtilityVending.Application.Abstractions.Queries;

/// <summary>
/// UtilityVending's view of "I need to know if this provider can be used right now."
/// Implemented in Providers module's Infrastructure layer. UtilityVending never
/// references Providers.Domain.Entities.Provider directly — it only ever holds a
/// ProviderId and asks this interface.
/// </summary>
public interface IProviderAvailabilityQuery
{
    Task<bool> IsAvailableForUseAsync(Guid providerId, CancellationToken cancelToken);
}
