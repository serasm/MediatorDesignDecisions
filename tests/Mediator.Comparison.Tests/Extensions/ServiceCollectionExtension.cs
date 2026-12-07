using Mediator.Comparison.Tests.TestData;
using Mediator.Core.Pipelines;
using Mediator.Core.Requests;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.Comparison.Tests.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddHandler<TRequest>(
        this IServiceCollection services,
        Func<TRequest, CancellationToken, Task<int>> handle,
        ServiceLifetime lifetime = ServiceLifetime.Singleton)
        where TRequest : IRequest<int>
    {
        services.Add(new ServiceDescriptor(
            typeof(IRequestHandler<TRequest, int>),
            _ => new DelegateHandler<TRequest, int>(handle),
            lifetime));
        return services;
    }

    public static IServiceCollection AddBehavior<TRequest>(
        this IServiceCollection services,
        Func<TRequest, CancellationToken, Func<Task<int>>, Task<int>> handle,
        ServiceLifetime lifetime = ServiceLifetime.Transient)
        where TRequest : IRequest<int>
    {
        services.Add(new ServiceDescriptor(
            typeof(IPipelineBehavior<TRequest, int>),
            _ => new DelegateBehavior<TRequest, int>(handle),
            lifetime));
        return services;
    }
}