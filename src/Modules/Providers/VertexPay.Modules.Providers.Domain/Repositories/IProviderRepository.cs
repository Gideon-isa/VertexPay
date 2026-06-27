using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Providers.Domain.Entities;

namespace VertexPay.Modules.Providers.Domain.Repositories;

public interface IProviderRepository
{
    Task<Provider?> GetByIdAsync(Guid providerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Used by the Provider Integration adapter layer to pick an available provider for
    /// a given utility category — filter the result by IsAvailableForUse before use.
    /// </summary>
    Task<IReadOnlyList<Provider>> GetByTypeAsync(UtilityType type, CancellationToken cancellationToken = default);

    void Insert(Provider provider);
}
