namespace VertexPay.Modules.Payments.Application.Abstractions.Queries;

public interface IPaymentQuery
{
    Task<bool> TransactionExistAsync(Guid transactionId, CancellationToken cancelToken);
    

}
