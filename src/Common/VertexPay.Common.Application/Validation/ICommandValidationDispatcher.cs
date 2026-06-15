namespace VertexPay.Common.Application.Validation;

public interface ICommandValidationDispatcher
{
    Task DispatcherAsync<TCommand>(TCommand command, CancellationToken token);
}
