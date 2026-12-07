using System.Collections.Concurrent;
using Mediator.Core.Requests;

namespace Mediator.TypedEntry;

public sealed class RequestEntryCache
{
    private readonly ConcurrentDictionary<Type, object> _entries = new();
    private readonly IRequestEntryFactory _factory;

    public RequestEntryCache(IRequestEntryFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public RequestEntry<TResponse> GetOrAdd<TResponse>(Type requestType)
        => (RequestEntry<TResponse>)_entries.GetOrAdd(
            requestType,
            static (type, factory) => factory.Create<TResponse>(type),
            _factory);
}