using Mediator.Core.Pipelines;
using Mediator.Core.Requests;

namespace Mediator.TypedEntry;

internal sealed class SharedIndexPipelineRunner<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IPipelineBehavior<TRequest, TResponse>[] _behaviors;
    private readonly IRequestHandler<TRequest, TResponse> _handler;
    private readonly TRequest _request;
    private readonly CancellationToken _cancellationToken;
    private readonly Func<Task<TResponse>> _next;
    private int _index = -1;

    public SharedIndexPipelineRunner(
        IPipelineBehavior<TRequest, TResponse>[] behaviors,
        IRequestHandler<TRequest, TResponse> handler,
        TRequest request,
        CancellationToken cancellationToken)
    {
        _behaviors = behaviors;
        _handler = handler;
        _request = request;
        _cancellationToken = cancellationToken;
        _next = Next;
    }

    public Task<TResponse> Run() => Next();

    private Task<TResponse> Next()
    {
        var index = ++_index;

        return index < _behaviors.Length
            ? _behaviors[index].HandleAsync(_request, _cancellationToken, _next)
            : _handler.HandleAsync(_request, _cancellationToken);
    }
}