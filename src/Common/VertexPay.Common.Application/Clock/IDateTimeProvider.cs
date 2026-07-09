namespace VertexPay.Common.Application.Clock;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
