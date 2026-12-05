using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.DependencyInjection;

using ICustomMediator = Mediator.Core.IMediator;
using IMediatRMediator = MediatR.IMediator;

namespace Mediator.Benchmarks.Benchmarks;

[MemoryDiagnoser]
[RankColumn]
[SimpleJob(warmupCount: 5, iterationCount: 25, launchCount: 8)]
public class PipelineBehaviors : MediatorBenchmarkBase
{
    [Params(0, 1, 3, 10, 20, 50, 100)]
    public int PipelineCount { get; set; }

    private ServiceProvider _provider = null!;

    private ICustomMediator _closurePipeline = null!;
    private ICustomMediator _reentrantPipeline = null!;
    private ICustomMediator _typedEntry = null!;
    private IMediatRMediator _mediatR = null!;

    private readonly TestData.CustomMediator.PipelineBehaviorsTestRequest
        _customRequest = new();

    private readonly TestData.MediatrMediator.PipelineBehaviorsTestRequest
        _mediatRRequest = new();

    [GlobalSetup]
    public void Setup()
    {
        base.GlobalSetup();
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
        services.AddLogging();
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<
                TestData.MediatrMediator.SendRequestTestRequest>();
            cfg.Lifetime = ServiceLifetime.Singleton;
            cfg.LicenseKey = base.LicenseKey;
        });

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

        _typedEntry =
            new Mediator.TypedEntry.MediatorTypedEntry(
                _provider,
                new Mediator.TypedEntry.RequestEntryCache(
                    new Mediator.TypedEntry.RequestEntryFactory()));

        _mediatR = _provider.GetRequiredService<IMediatRMediator>();

        // Warmup

        _closurePipeline
            .SendAsync(_customRequest, CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        _reentrantPipeline
            .SendAsync(_customRequest, CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        _typedEntry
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
    public Task<int> TypedEntry()
        => _typedEntry.SendAsync(
            _customRequest,
            CancellationToken.None);

    [Benchmark]
    public Task<int> MediatR()
        => _mediatR.Send(
            _mediatRRequest,
            CancellationToken.None);
}
