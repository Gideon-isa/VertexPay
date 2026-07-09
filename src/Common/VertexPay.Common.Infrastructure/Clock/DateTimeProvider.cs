using VertexPay.Common.Application.Clock;

namespace VertexPay.Common.Infrastructure.Clock;

internal class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
