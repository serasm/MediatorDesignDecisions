using Mediator.Core.Pipelines;
using Mediator.Core.Requests;

namespace Mediator.TypedEntry.Tests.TestData;

public sealed class DelegateBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly Func<TRequest, CancellationToken, Func<Task<TResponse>>, Task<TResponse>> _handle;

    public DelegateBehavior(Func<TRequest, CancellationToken, Func<Task<TResponse>>, Task<TResponse>> handle)
        => _handle = handle;

    public Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken, Func<Task<TResponse>> next)
        => _handle(request, cancellationToken, next);
}