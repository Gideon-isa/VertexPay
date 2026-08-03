using VertexPay.Common.Application.Extensions;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Common.Messages.Payments;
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
        if (!Enum.TryParse<Currency>(cmd.Currency, true, out Currency currency))
        {
            return Result.Failure<InitiatePaymentResult>(PaymentErrors.InvalidCurrency(cmd.Currency));
        }

        if (!Enum.TryParse<PaymentProvider>(cmd.PaymentProvider, true, out PaymentProvider paymentProvider))
        {
            return Result.Failure<InitiatePaymentResult>(PaymentErrors.InvalidPaymentProvider(cmd.Currency));
        }

        if (await paymentQuery.TransactionExistAsync(cmd.TransactionId, cancleToken))
        {
            return Result.Failure<InitiatePaymentResult>(PaymentErrors.AlreadyInitiated(cmd.TransactionId));
        }

        Result<IPaymentGatewayClient> gatewayClient = gatewayClientResolver.Resolve(paymentProvider);
        if (gatewayClient.IsFailure)
        {
            return Result.Failure<InitiatePaymentResult>(PaymentErrors.UnsupportedProvider(paymentProvider));
        }

        Result<InitiatePaymentResult> result = await Money.Create(cmd.Amount, currency)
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

