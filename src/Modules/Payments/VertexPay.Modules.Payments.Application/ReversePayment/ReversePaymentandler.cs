using VertexPay.Common.Domain;
using VertexPay.Modules.Payments.Domain.Entities;
using VertexPay.Modules.Payments.Domain.Errors;
using VertexPay.Modules.Payments.Domain.Repositories;

namespace VertexPay.Modules.Payments.Application.ReversePayment;

public sealed class ReversePaymentandler(IPaymentRepository paymentRepo)
{

    public async Task<Result> Handle(ReversePaymentCommand cmd, CancellationToken ct)
    {
        Payment payment = await paymentRepo.GetByProviderReferenceAsync(cmd.ProviderReference, ct);
        if (payment is null)
        {
            return Result.Failure(PaymentErrors.NotFoundByProviderReference(cmd.ProviderReference));
        }

        Result result = payment.MarkReversed(cmd.WebhookPayloadHash);
        if (result.IsFailure)
        {
            return result;
        }

        await paymentRepo.AddAsync(payment, ct);
        return Result.Success();
    }
}
