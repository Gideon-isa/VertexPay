using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.AspNetCore.Mvc.Abstractions;

namespace VertexPay.Api.OpenApi.Processors;

internal static class ActionDescriptorExtensions
{

    private static readonly ConcurrentDictionary<(Type, string), PropertyInfo?> _propertyCache = new();

    public static T? TryGetPropertyValue<T>(this ActionDescriptor descriptor, string propertyName, T? defaultValue = default)
    {
        if (descriptor is null || string.IsNullOrEmpty(propertyName))
        {
            return defaultValue;
        }

        Type type = descriptor.GetType();

        PropertyInfo propertyInfo = _propertyCache.GetOrAdd((type, propertyName), key =>
        {
            (Type? t, string? propName) = key;
            return t.GetRuntimeProperty(propName);
        });

        if (propertyInfo == null)
        {
            return defaultValue;
        }

        return propertyInfo.GetValue(descriptor) is T value ? value : defaultValue;
    }
}
