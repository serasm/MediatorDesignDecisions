using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using Mediator.Core.Pipelines;
using Mediator.Core.Requests;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.ColdStartLab;

public sealed class InstrumentedInvokerCache
{
    private readonly ConcurrentDictionary<
        (Type RequestType, Type ResponseType),
        (Type RequestHandlerType, Delegate Invoker)> _cache = new();

    public (Type RequestHandlerType, Delegate Invoker) GetOrAdd<TResponse>(
        Type requestType,
        Func<Type, (Type RequestHandlerType, Delegate Invoker)> factory)
    {
        using var scope = PhaseRecorder.Measure(Phase.InvokerCacheGetOrAdd);

        return _cache.GetOrAdd(
            (requestType, typeof(TResponse)),
            static (key, f) => f(key.RequestType),
            factory);
    }
}

public sealed class InstrumentedPipelineFactory
{
    private readonly ConcurrentDictionary<(Type RequestType, Type ResponseType), Delegate> _cache = new();

    private static readonly MethodInfo BuildMethod =
        typeof(InstrumentedPipelineFactory)
            .GetMethod(nameof(Build), BindingFlags.Static | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException("Method 'Build' not found");

    public Delegate GetOrAdd<TResponse>(
        Type requestType,
        Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>> handlerInvoker)
    {
        using var scope = PhaseRecorder.Measure(Phase.PipelineCacheGetOrAdd);

        return _cache.GetOrAdd(
            (requestType, typeof(TResponse)),
            static (key, invoker) => BuildClosedPipeline(key.RequestType, invoker),
            handlerInvoker);
    }

    private static Delegate BuildClosedPipeline<TResponse>(
        Type requestType,
        Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>> handlerInvoker)
    {
        using var scope = PhaseRecorder.Measure(Phase.BuildPipeline);

        return (Delegate)BuildMethod
            .MakeGenericMethod(requestType, typeof(TResponse))
            .Invoke(null, new object[] { handlerInvoker })!;
    }

    private static Func<IServiceProvider, object, IRequest<TResponse>, CancellationToken, Task<TResponse>>
        Build<TRequest, TResponse>(
            Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>> handlerInvoker)
        where TRequest : IRequest<TResponse>
    {
        return (serviceProvider, handlerObject, request, cancellationToken) =>
        {
            IPipelineBehavior<TRequest, TResponse>[] pipelines;

            using (PhaseRecorder.Measure(Phase.ResolveBehaviors))
            {
                var services = serviceProvider.GetServices<IPipelineBehavior<TRequest, TResponse>>();
                pipelines = services as IPipelineBehavior<TRequest, TResponse>[] ?? services.ToArray();
            }

            using (PhaseRecorder.Measure(Phase.FirstInvoke))
            {
                return pipelines.Length == 0
                    ? handlerInvoker(handlerObject, request, cancellationToken)
                    : RunPipeline(pipelines, handlerInvoker, handlerObject, request, cancellationToken);
            }
        };
    }

    private static Task<TResponse> RunPipeline<TRequest, TResponse>(
        IPipelineBehavior<TRequest, TResponse>[] pipelines,
        Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>> handlerInvoker,
        object handlerObject,
        IRequest<TResponse> request,
        CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
    {
        int index = -1;

        Task<TResponse> Next()
        {
            index++;

            return index < pipelines.Length
                ? pipelines[index].HandleAsync((TRequest)request, cancellationToken, Next)
                : handlerInvoker(handlerObject, request, cancellationToken);
        }

        return Next();
    }
}

public sealed class InstrumentedMediator
{
    private readonly IServiceProvider _serviceProvider;
    private readonly InstrumentedInvokerCache _requestHandlerInvokerCache;
    private readonly InstrumentedPipelineFactory _pipelineFactory;

    public InstrumentedMediator(
        IServiceProvider serviceProvider,
        InstrumentedInvokerCache requestHandlerInvokerCache,
        InstrumentedPipelineFactory pipelineFactory)
    {
        _serviceProvider = serviceProvider;
        _requestHandlerInvokerCache = requestHandlerInvokerCache;
        _pipelineFactory = pipelineFactory;
    }

    public async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> query, CancellationToken cancellationToken = default)
    {
        var requestType = query.GetType();
        var (handlerType, invokerObj) = _requestHandlerInvokerCache
            .GetOrAdd<TResponse>(requestType, BuildRequestHandlerInfo<TResponse>);

        var invoker = (Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>>)invokerObj;

        object handler;
        using (PhaseRecorder.Measure(Phase.ResolveHandler))
        {
            handler = _serviceProvider.GetService(handlerType)
                      ?? throw new InvalidOperationException($"No handler registered for type {handlerType.Name}");
        }

        var pipelineInvoker =
            (Func<IServiceProvider, object, IRequest<TResponse>, CancellationToken, Task<TResponse>>)_pipelineFactory.GetOrAdd(
                requestType, invoker);

        return await pipelineInvoker(_serviceProvider, handler, query, cancellationToken);
    }

    private static (Type QueryHandlerType, Delegate Invoker) BuildRequestHandlerInfo<TResponse>(Type requestType)
    {
        var responseType = typeof(TResponse);

        Type handlerType;
        MethodInfo handleMethod;
        using (PhaseRecorder.Measure(Phase.Reflection))
        {
            handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);
            handleMethod = handlerType.GetMethod("HandleAsync")
                           ?? throw new InvalidOperationException($"No handle method registered for type {handlerType.Name}");
        }

        Expression<Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>>> lambda;
        using (PhaseRecorder.Measure(Phase.ExprBuild))
        {
            var handlerParam = Expression.Parameter(typeof(object), "handler");
            var requestParam = Expression.Parameter(typeof(IRequest<TResponse>), "request");
            var ctParam = Expression.Parameter(typeof(CancellationToken), "cancellationToken");

            var body = Expression.Call(
                Expression.Convert(handlerParam, handlerType),
                handleMethod,
                Expression.Convert(requestParam, requestType),
                ctParam);

            lambda = Expression.Lambda<Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>>>(
                body, handlerParam, requestParam, ctParam);
        }

        Func<object, IRequest<TResponse>, CancellationToken, Task<TResponse>> compiled;
        using (PhaseRecorder.Measure(Phase.ExprCompile))
        {
            compiled = lambda.Compile();
        }

        return (handlerType, compiled);
    }
}
