using Mediator.Core;
using Mediator.Core.Requests;

namespace Mediator.TypedEntry;

public class MediatorTypedEntry : IMediator
{
    private readonly IServiceProvider _serviceProvider;
    private readonly RequestEntryCache _entries;

    public MediatorTypedEntry(IServiceProvider serviceProvider, RequestEntryCache entries)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _entries = entries ?? throw new ArgumentNullException(nameof(entries));
    }

    public Task<TResponse> SendAsync<TResponse>(
        IRequest<TResponse> query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        return _entries
            .GetOrAdd<TResponse>(query.GetType())
            .SendAsync(_serviceProvider, query, cancellationToken);
    }
}