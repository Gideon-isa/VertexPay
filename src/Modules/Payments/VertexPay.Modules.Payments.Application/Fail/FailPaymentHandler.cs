using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Domain.Entities;
using VertexPay.Modules.Payments.Domain.Errors;
using VertexPay.Modules.Payments.Domain.Repositories;

namespace VertexPay.Modules.Payments.Application.Fail;

public sealed class FailPaymentHandler(IPaymentRepository paymentRepository)
{
    public async Task<Result> Handle(FailPaymentCommand cmd, CancellationToken cancelToken)
    {
        Payment payment = await paymentRepository.GetByProviderReferenceAsync(cmd.ProviderReference, cancelToken);

        if (payment is null)
        {
            return Result.Failure(PaymentErrors.NotFoundByProviderReference(cmd.ProviderReference));
        }

        Result result = payment.MarkFailed(cmd.Reason, cmd.WebhookPayloadHash);

        if (result.IsFailure)
        {
            return result;
        }

        await paymentRepository.AddAsync(payment, cancelToken);
        return Result.Success();
    }
}
