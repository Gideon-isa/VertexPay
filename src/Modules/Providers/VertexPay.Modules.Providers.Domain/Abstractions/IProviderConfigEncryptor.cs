namespace VertexPay.Modules.Providers.Domain.Abstractions;

/// <summary>
/// Per PRD §7: "Provider API keys and secrets stored encrypted at rest (AES-256)."
/// Provider.Create/UpdateConfig already demand an ENCRYPTED string — this is the
/// thing that produces it. The Application handler calls this BEFORE constructing
/// or updating a Provider; the domain layer never sees plaintext.
/// </summary>
public interface IProviderConfigEncryptor
{
    string Encrypt(string plaintextConfig);
}
