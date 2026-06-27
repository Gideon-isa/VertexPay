namespace VertexPay.Modules.Ledger.Domain.Entities;

public readonly record struct CommissionCalculation(
    decimal GrossAmount,
    decimal CommissionAmount,
    decimal ProviderPayableAmount);
