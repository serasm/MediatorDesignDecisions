using Mediator.Core.Pipelines;
using Mediator.Core.Requests;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.TypedEntry;

internal sealed class TypedRequestEntry<TRequest, TResponse> : RequestEntry<TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IPipelineExecutor<TRequest, TResponse> _executor;

    // Set once behaviors were resolved and none are registered; later calls skip resolution.
    private volatile bool _noBehaviors;

    public TypedRequestEntry(IPipelineExecutor<TRequest, TResponse> executor)
    {
        _executor = executor;
    }

    public override Task<TResponse> SendAsync(
        IServiceProvider serviceProvider,
        IRequest<TResponse> request,
        CancellationToken cancellationToken)
    {
        var handler = (IRequestHandler<TRequest, TResponse>?)serviceProvider
                          .GetService(typeof(IRequestHandler<TRequest, TResponse>))
                      ?? throw new InvalidOperationException(
                          $"No handler registered for type {typeof(IRequestHandler<TRequest, TResponse>).Name}");

        var typedRequest = (TRequest)request;

        if (_noBehaviors)
            return handler.HandleAsync(typedRequest, cancellationToken);

        // Behaviors are resolved on every call while any exist: Scoped/Transient instances can differ.
        var services = serviceProvider.GetServices<IPipelineBehavior<TRequest, TResponse>>();
        var behaviors = services as IPipelineBehavior<TRequest, TResponse>[] ?? services.ToArray();

        if (behaviors.Length == 0)
        {
            _noBehaviors = true;
            return handler.HandleAsync(typedRequest, cancellationToken);
        }

        return _executor.Execute(behaviors, handler, typedRequest, cancellationToken);
    }
}