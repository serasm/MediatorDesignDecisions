using Mediator.Core.Pipelines;
using Mediator.Core.Requests;

namespace Mediator.TypedEntry;

public sealed class SharedIndexPipelineExecutor<TRequest, TResponse> : IPipelineExecutor<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public Task<TResponse> Execute(
        IPipelineBehavior<TRequest, TResponse>[] behaviors,
        IRequestHandler<TRequest, TResponse> handler,
        TRequest request,
        CancellationToken cancellationToken)
        => new SharedIndexPipelineRunner<TRequest, TResponse>(behaviors, handler, request, cancellationToken).Run();
}