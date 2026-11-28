using System.Collections.Concurrent;

namespace Mediator.ReentrantPipeline;

public sealed class RequestHandlerInvokerCache
{
    private readonly ConcurrentDictionary<
        (Type RequestType, Type ResponseType),
        (Type RequestHandlerType, Delegate Invoker)> _cache = new();

    public (Type RequestHandlerType, Delegate Invoker) GetOrAdd<TResponse>(
        Type requestType,
        Func<Type, (Type RequestHandlerType, Delegate Invoker)> factory)
        => _cache.GetOrAdd(
            (requestType, typeof(TResponse)),
            static (key, f) => f(key.RequestType),
            factory);
}