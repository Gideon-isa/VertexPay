using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using VertexPay.Common.Application.Messaging;
using VertexPay.Common.Domain;

namespace VertexPay.Common.Infrastructure.Outbox;

public static class DomainEventHandlersFactory
{
    private static readonly ConcurrentDictionary<string, Type[]> HandlerDictionary = new();

    public static IEnumerable<IDomainEventHandler> GetHandlers(Type type, IServiceProvider serviceProvider, Assembly assembly)
    {
        Type[] domainEventHandlerTypes = HandlerDictionary.GetOrAdd($"{assembly.GetName().Name}{type.Name}", _ =>
        {
            Type[] domainEventHandlerTypes = [.. assembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IDomainEventHandler<>)
            .MakeGenericType(type)))];

            return domainEventHandlerTypes;

        });

        List<IDomainEventHandler> handlers = [];

        foreach (Type domainEventHandlerType in domainEventHandlerTypes)
        {
            object domainEventHandler = serviceProvider.GetRequiredService(domainEventHandlerType);
            handlers.Add((domainEventHandler as IDomainEventHandler)!);
        }
        return handlers;
    }
}
