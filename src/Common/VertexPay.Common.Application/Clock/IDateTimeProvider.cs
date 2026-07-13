namespace VertexPay.Common.Application.Clock;

public interface IDateTimeProvider
{
    DateTimeOffset Now { get; }
}
