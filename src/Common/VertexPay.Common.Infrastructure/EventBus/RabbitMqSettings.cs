namespace VertexPay.Common.Infrastructure.EventBus;

public sealed class RabbitMqSettings
{
    public static string SectionName { get;  } = nameof(RabbitMqSettings);
    public string Host { get; init; }
    public string Port { get; init; }
    public string UserName { get; init; }
    public string Password { get; init; }
}


