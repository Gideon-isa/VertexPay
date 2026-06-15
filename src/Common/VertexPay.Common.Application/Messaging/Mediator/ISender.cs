using VertexPay.Common.Application.Messaging.Request;

namespace VertexPay.Common.Application.Messaging.Mediator;

/// <summary>
/// Defines a contract for sending requests within the application. The ISender interface provides a method for sending requests of a specific type, allowing for decoupled communication between different parts of the application. Implementers of this interface can use it to send requests to registered handlers that process those requests asynchronously. The Send method takes a request object and a cancellation token, enabling graceful cancellation of the operation if needed.
/// </summary>
public interface ISender
{
    Task<TResponse> Send<TResponse>(ICustomRequest<TResponse> request, CancellationToken cancellationToken = default);
}
