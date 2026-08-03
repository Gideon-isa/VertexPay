using VertexPay.Common.Application.Extensions;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Domain.ValueObjects;
using VertexPay.Modules.Transactions.Domain.Enum;

namespace VertexPay.Modules.Transactions.Application.CreateTransaction;

public sealed record CreateTransactionCommand(VertexExecutionContext ExecutionContext, TransactionType Type, decimal Amount, Currency Currency, string IdempotencyKeyValue);
