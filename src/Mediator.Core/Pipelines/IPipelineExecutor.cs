using Mediator.Core.Requests;

namespace Mediator.Core.Pipelines;

public interface IPipelineExecutor<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Execute(
        IPipelineBehavior<TRequest, TResponse>[] behaviors,
        IRequestHandler<TRequest, TResponse> handler,
        TRequest request,
        CancellationToken cancellationToken);
}