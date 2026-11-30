using BenchmarkDotNet.Attributes;
using Mediator.Baseline;
using Mediator.Benchmarks.TestData;
using Mediator.ClosurePipeline;
using Mediator.Core;
using Mediator.Core.Requests;
using Mediator.HandlerInvokerCache;
using Mediator.ReentrantPipeline;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mediator.Benchmarks.Benchmarks;

[MemoryDiagnoser]
[RankColumn]
[SimpleJob(warmupCount: 8, iterationCount: 25, launchCount: 5)]
public class SendRequest
{
    [Params(ServiceLifetime.Singleton, ServiceLifetime.Scoped, ServiceLifetime.Transient)]
    public ServiceLifetime HandlerLifetime { get; set; }

    private ServiceProvider _rootProvider = null!;
    private IServiceScope? _scope;

    private IMediator _baseline = null!;
    private IMediator _handlerInvokerCache = null!;
    private IMediator _closurePipeline = null!;
    private IMediator _reentrantPipeline = null!;

    private IRequestHandler<SendRequestTestRequest, int> _handlerViaInterface = null!;
    private readonly SendRequestTestRequest _request = new();

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.Add(new ServiceDescriptor(
            typeof(IRequestHandler<SendRequestTestRequest, int>), typeof(SendRequestTestRequestHandler), HandlerLifetime));

        _rootProvider = services.BuildServiceProvider();

        IServiceProvider provider = _rootProvider;
        if (HandlerLifetime == ServiceLifetime.Scoped)
        {
            _scope = _rootProvider.CreateScope();
            provider = _scope.ServiceProvider;
        }

        _baseline = new MediatorBaseline(provider);
        _handlerInvokerCache = new MediatorHandlerInvokerCache(provider);
        _closurePipeline = new MediatorClosurePipeline(
            provider, new Mediator.ClosurePipeline.RequestHandlerInvokerCache(), new Mediator.ClosurePipeline.PipelineFactory());
        _reentrantPipeline = new MediatorReentrantPipeline(
            provider, new Mediator.ReentrantPipeline.RequestHandlerInvokerCache(), new Mediator.ReentrantPipeline.PipelineFactory());

        _handlerViaInterface = new SendRequestTestRequestHandler();

        _handlerInvokerCache.SendAsync(_request, CancellationToken.None).GetAwaiter().GetResult();
        _closurePipeline.SendAsync(_request, CancellationToken.None).GetAwaiter().GetResult();
        _reentrantPipeline.SendAsync(_request, CancellationToken.None).GetAwaiter().GetResult();
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _scope?.Dispose();
        _rootProvider.Dispose();
    }

    [Benchmark(Baseline = true)]
    public Task<int> Basic() => _baseline.SendAsync(_request, CancellationToken.None);

    [Benchmark]
    public Task<int> HandlersCache() => _handlerInvokerCache.SendAsync(_request, CancellationToken.None);

    [Benchmark]
    public Task<int> PipelineOptimization() => _closurePipeline.SendAsync(_request, CancellationToken.None);

    [Benchmark]
    public Task<int> PipelineFactoryOptimization() => _reentrantPipeline.SendAsync(_request, CancellationToken.None);

    [Benchmark]
    public Task<int> DirectViaInterface() => _handlerViaInterface.HandleAsync(_request, CancellationToken.None);

    [Benchmark]
    public async Task<int> ScopeOnly()
    {
        using var scope = _rootProvider.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<IRequestHandler<SendRequestTestRequest, int>>();
        return await handler.HandleAsync(_request, CancellationToken.None);
    }
}