using VertexPay.Common.Application.Extensions;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Payments.Application.Abstractions;
using VertexPay.Modules.Payments.Application.Abstractions.Queries;
using VertexPay.Modules.Payments.Application.Models;
using VertexPay.Modules.Payments.Domain.Entities;
using VertexPay.Modules.Payments.Domain.Enum;
using VertexPay.Modules.Payments.Domain.Errors;
using VertexPay.Modules.Payments.Domain.Repositories;

namespace VertexPay.Modules.Payments.Application.Initiate;

public sealed class InitiatePaymentHandler(
    IPaymentRepository paymentRepository, 
    IPaymentGatewayClientResolver gatewayClientResolver,
    IPaymentQuery paymentQuery)
{

    public async Task<Result<InitiatePaymentResult>> Handle(InitiatePaymentCommand cmd, CancellationToken cancleToken)
    {
        if (await paymentQuery.TransactionExistAsync(cmd.TransactionId, cancleToken))
        {
            return Result.Failure<InitiatePaymentResult>(PaymentErrors.AlreadyInitiated(cmd.TransactionId));
        }
        Result<IPaymentGatewayClient> paymentClient = gatewayClientResolver.Resolve(cmd.PaymentProvider);
        if (paymentClient.IsFailure)
        {
            return Result.Failure<InitiatePaymentResult>(paymentClient.Error);
        }

        Result<IPaymentGatewayClient> gatewayClient = gatewayClientResolver.Resolve(cmd.PaymentProvider);
        if (gatewayClient.IsFailure)
        {
            return Result.Failure<InitiatePaymentResult>(PaymentErrors.UnsupportedProvider(cmd.PaymentProvider));
        }

        Result<InitiatePaymentResult> result = await Money.Create(cmd.Amount, cmd.Currency)
            .BindAsync(async money =>
            {
                Result<GatewaySessionResult> sessionResult = await gatewayClient.Value.InitializeSessionAsync(new(), cancleToken);

                    return sessionResult.Bind(session => Payment.Create(cmd.TransactionId, PaymentProvider.Paystack, session.ProviderReference, money)
                                        .Map(payment => new PaymentInitializationResult(payment, session.CheckoutUrl)));
            })
            .TapAsync(async x => await paymentRepository.AddAsync(x.Payment, cancleToken))
            .MapAsync(x => new InitiatePaymentResult(x.Payment.Id, x.CheckoutUrl));

        return result;
    }
}

