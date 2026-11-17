using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Providers.Domain.Abstractions;
using VertexPay.Modules.Providers.Domain.Repositories;

namespace VertexPay.Modules.Providers.Application.CreateProvider;

public sealed record CreateProviderCommand(string Name, UtilityType UtilityType, string PlaintextConfig);

public sealed class CreateProviderHandler(IProviderRepository providerRepository, IProviderConfigEncryptor configEncryptor)
{ 
    public async Task<Result<Guid>> Handle(CreateProviderCommand cmd, CancellationToken cancelSToken)
    {
        string encryptedConfig = configEncryptor.Encrypt(cmd.PlaintextConfig);
    }

};
