using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Engines;
using Mediator.Baseline;
using Mediator.Benchmarks.TestData;
using Mediator.ClosurePipeline;
using Mediator.Core;
using Mediator.Core.Requests;
using Mediator.HandlerInvokerCache;
using Mediator.ReentrantPipeline;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.Benchmarks.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RunStrategy.ColdStart, launchCount: 15, warmupCount: 0, iterationCount: 1)]
public class ColdStart
{
    private ServiceProvider _provider = null!;
    private IMediator _baseline = null!;
    private IMediator _handlerInvokerCache = null!;
    private IMediator _closurePipeline = null!;
    private IMediator _reentrantPipeline = null!;
    private readonly ColdStartTestRequest _request = new();

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IRequestHandler<ColdStartTestRequest, int>, ColdStartTestRequestHandler>();
        _provider = services.BuildServiceProvider();

        _baseline = new MediatorBaseline(_provider);
        _handlerInvokerCache = new MediatorHandlerInvokerCache(_provider);
        _closurePipeline = new MediatorClosurePipeline(
            _provider, new Mediator.ClosurePipeline.RequestHandlerInvokerCache(), new Mediator.ClosurePipeline.PipelineFactory());
        _reentrantPipeline = new MediatorReentrantPipeline(
            _provider, new Mediator.ReentrantPipeline.RequestHandlerInvokerCache(), new Mediator.ReentrantPipeline.PipelineFactory());
    }

    [GlobalCleanup]
    public void Cleanup() => _provider.Dispose();

    [Benchmark(Baseline = true)]
    public Task<int> Basic() => _baseline.SendAsync<int>(_request, CancellationToken.None);

    [Benchmark]
    public Task<int> HandlersCache() => _handlerInvokerCache.SendAsync<int>(_request, CancellationToken.None);

    [Benchmark]
    public Task<int> PipelineOptimization() => _closurePipeline.SendAsync<int>(_request, CancellationToken.None);

    [Benchmark]
    public Task<int> PipelineFactoryOptimization() => _reentrantPipeline.SendAsync<int>(_request, CancellationToken.None);
}