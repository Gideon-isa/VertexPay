using VertexPay.Common.Application.Extensions;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Payments.Domain.Abstractions;
using VertexPay.Modules.Payments.Domain.Entities;
using VertexPay.Modules.Payments.Domain.Errors;
using VertexPay.Modules.Payments.Domain.Repositories;

namespace VertexPay.Modules.Payments.Application.Confirm;

public sealed class ConfirmPaymentHandler(IPaymentRepository paymentRepository)
{
    public async Task<Result> Handle(ConfirmPaymentCommand cmd, CancellationToken cancelToken)
    {
        Payment payment = await paymentRepository.GetByProviderReferenceAsync(cmd.ProviderReference, cancelToken);

        if (payment is null)
        {
            return Result.Failure(PaymentErrors.NotFoundByProviderReference(cmd.ProviderReference));
        }

        Result result = Money.Create(cmd.ConfirmedAmount, cmd.Currency)
             .Bind<Money>(money => payment.MarkSuccess(money, cmd.WebhookPayloadHash));

        if (result.IsFailure)
        {
            return result;
        }


        await paymentRepository.AddAsync(payment, cancelToken);
        return Result.Success();
    }
}
