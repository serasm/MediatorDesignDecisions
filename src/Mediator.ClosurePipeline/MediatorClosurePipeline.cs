using System.Linq.Expressions;
using System.Reflection;
using Mediator.Core;
using Mediator.Core.Pipelines;
using Mediator.Core.Requests;

namespace Mediator.ClosurePipeline;

public class MediatorClosurePipeline : IMediator
{
    private readonly IServiceProvider _serviceProvider;
    private readonly RequestHandlerInvokerCache _requestHandlerInvokerCache;
    private readonly IPipelineFactory _pipelineFactory;

    public MediatorClosurePipeline(IServiceProvider serviceProvider, RequestHandlerInvokerCache requestHandlerInvokerCache, IPipelineFactory pipelineFactory)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _requestHandlerInvokerCache = requestHandlerInvokerCache ?? throw new ArgumentNullException(nameof(requestHandlerInvokerCache));
        _pipelineFactory = pipelineFactory ?? throw new ArgumentNullException(nameof(pipelineFactory));
    }
    
    public Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> query, CancellationToken cancellationToken = default)
    {
        var requestType = query.GetType();
        var (handlerType, invokerObj) = _requestHandlerInvokerCache
            .GetOrAdd<TResponse>(requestType, BuildRequestHandlerInfo<TResponse>);
        
        var invoker = (Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>>)invokerObj;
        
        var handler = _serviceProvider.GetService(handlerType)
                      ?? throw new InvalidOperationException($"No handler registered for type {handlerType.Name}");

        var pipelineInvoker =
            (Func<IServiceProvider, object, IRequest<TResponse>, CancellationToken, Task<TResponse>>)_pipelineFactory.GetOrAdd(
                requestType, invoker);
        
        return pipelineInvoker(
            _serviceProvider, 
            handler, 
            query, 
            cancellationToken);
    }
    
    private static Task<TResponse> InvokeHandler<TRequest, TResponse>(
        object handler,
        IRequest<TResponse> request,
        CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
    {
        return ((IRequestHandler<TRequest, TResponse>)handler)
            .HandleAsync(
                (TRequest)request,
                cancellationToken);
    }
    
    private static readonly MethodInfo InvokeHandlerMethod =
        typeof(MediatorClosurePipeline)
            .GetMethod(
                nameof(InvokeHandler),
                BindingFlags.Static | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException();

    private static (Type QueryHandlerType, Delegate Invoker) BuildRequestHandlerInfo<TResponse>(Type requestType)
    {
        var invoker =
            InvokeHandlerMethod
                .MakeGenericMethod(
                    requestType,
                    typeof(TResponse))
                .CreateDelegate<
                    Func<object,
                        IRequest<TResponse>,
                        CancellationToken,
                        Task<TResponse>>>();

        return (
            typeof(IRequestHandler<,>)
                .MakeGenericType(
                    requestType,
                    typeof(TResponse)),
            invoker);
    }
}