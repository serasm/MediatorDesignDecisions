using Mediator.Core.Requests;

namespace Mediator.TypedEntry.Tests.TestData;

public sealed class DelegateHandler<TRequest, TResponse> : IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly Func<TRequest, CancellationToken, Task<TResponse>> _handle;

    public DelegateHandler(Func<TRequest, CancellationToken, Task<TResponse>> handle) => _handle = handle;

    public Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken)
        => _handle(request, cancellationToken);
}