using BenchmarkDotNet.Attributes;
using Mediator.Benchmarks.TestData;
using Mediator.ClosurePipeline;
using Mediator.Core;
using Mediator.Core.Pipelines;
using Mediator.Core.Requests;
using Mediator.ReentrantPipeline;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.Benchmarks.Benchmarks;

[MemoryDiagnoser]
[RankColumn]
[SimpleJob(warmupCount: 5, iterationCount: 25, launchCount: 8)]
public class PipelineBehaviors
{
    [Params(0, 1, 3, 10, 20, 50, 100)] public int PipelineCount { get; set; }

    private ServiceProvider _provider = null!;
    private IMediator _closurePipeline = null!;
    private IMediator _reentrantPipeline = null!;
    private readonly PipelineBehaviorsTestRequest _request = new();

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();

        services
            .AddSingleton<IRequestHandler<PipelineBehaviorsTestRequest, int>, PipelineBehaviorsTestRequestHandler>();

        for (var i = 0; i < PipelineCount; i++)
            services.AddTransient<IPipelineBehavior<PipelineBehaviorsTestRequest, int>, NoOpPipelineBehavior>();

        _provider = services.BuildServiceProvider();

        _closurePipeline = new MediatorClosurePipeline(
            _provider, new Mediator.ClosurePipeline.RequestHandlerInvokerCache(),
            new Mediator.ClosurePipeline.PipelineFactory());
        _reentrantPipeline = new MediatorReentrantPipeline(
            _provider, new Mediator.ReentrantPipeline.RequestHandlerInvokerCache(),
            new Mediator.ReentrantPipeline.PipelineFactory());

        _closurePipeline.SendAsync(_request, CancellationToken.None).GetAwaiter().GetResult();
        _reentrantPipeline.SendAsync(_request, CancellationToken.None).GetAwaiter().GetResult();
    }

    [GlobalCleanup]
    public void Cleanup() => _provider.Dispose();

    [Benchmark(Baseline = true)]
    public Task<int> PipelineOptimization() => _closurePipeline.SendAsync(_request, CancellationToken.None);

    [Benchmark]
    public Task<int> PipelineFactoryOptimization() => _reentrantPipeline.SendAsync(_request, CancellationToken.None);
}