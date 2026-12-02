using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.DependencyInjection;

using ICustomMediator = Mediator.Core.IMediator;
using IMediatRMediator = MediatR.Mediator;

namespace Mediator.Benchmarks.Benchmarks;

[MemoryDiagnoser]
[RankColumn]
[SimpleJob(warmupCount: 5, iterationCount: 25, launchCount: 8)]
public class PipelineBehaviors
{
    [Params(0, 1, 3, 10, 20, 50, 100)]
    public int PipelineCount { get; set; }

    private ServiceProvider _provider = null!;

    private ICustomMediator _closurePipeline = null!;
    private ICustomMediator _reentrantPipeline = null!;
    private IMediatRMediator _mediatR = null!;

    private readonly TestData.CustomMediator.PipelineBehaviorsTestRequest
        _customRequest = new();

    private readonly TestData.MediatrMediator.PipelineBehaviorsTestRequest
        _mediatRRequest = new();

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();

        // Custom mediator

        services.AddSingleton<
            Mediator.Core.Requests.IRequestHandler<
                TestData.CustomMediator.PipelineBehaviorsTestRequest,
                int>,
            TestData.CustomMediator.PipelineBehaviorsTestRequestHandler>();

        for (var i = 0; i < PipelineCount; i++)
        {
            services.AddTransient<
                Mediator.Core.Pipelines.IPipelineBehavior<
                    TestData.CustomMediator.PipelineBehaviorsTestRequest,
                    int>,
                TestData.CustomMediator.NoOpPipelineBehavior>();
        }

        // MediatR

        services.AddSingleton<
            MediatR.IRequestHandler<
                TestData.MediatrMediator.PipelineBehaviorsTestRequest,
                int>,
            TestData.MediatrMediator.PipelineBehaviorsTestRequestHandler>();

        for (var i = 0; i < PipelineCount; i++)
        {
            services.AddTransient<
                MediatR.IPipelineBehavior<
                    TestData.MediatrMediator.PipelineBehaviorsTestRequest,
                    int>,
                TestData.MediatrMediator.NoOpPipelineBehavior>();
        }

        _provider = services.BuildServiceProvider();

        _closurePipeline =
            new Mediator.ClosurePipeline.MediatorClosurePipeline(
                _provider,
                new Mediator.ClosurePipeline.RequestHandlerInvokerCache(),
                new Mediator.ClosurePipeline.PipelineFactory());

        _reentrantPipeline =
            new Mediator.ReentrantPipeline.MediatorReentrantPipeline(
                _provider,
                new Mediator.ReentrantPipeline.RequestHandlerInvokerCache(),
                new Mediator.ReentrantPipeline.PipelineFactory());

        _mediatR =
            new MediatR.Mediator(_provider);

        // Warmup

        _closurePipeline
            .SendAsync(_customRequest, CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        _reentrantPipeline
            .SendAsync(_customRequest, CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        _mediatR
            .Send(_mediatRRequest, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _provider.Dispose();
    }

    [Benchmark(Baseline = true)]
    public Task<int> ClosurePipeline()
        => _closurePipeline.SendAsync(
            _customRequest,
            CancellationToken.None);

    [Benchmark]
    public Task<int> ReentrantPipeline()
        => _reentrantPipeline.SendAsync(
            _customRequest,
            CancellationToken.None);

    [Benchmark]
    public Task<int> MediatR()
        => _mediatR.Send(
            _mediatRRequest,
            CancellationToken.None);
}
