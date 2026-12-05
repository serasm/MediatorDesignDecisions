using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Engines;
using Microsoft.Extensions.DependencyInjection;

using ICustomMediator = Mediator.Core.IMediator;
using IMediatRMediator = MediatR.IMediator;

namespace Mediator.Benchmarks.Benchmarks;

[MemoryDiagnoser]
[RankColumn]
[SimpleJob(
    RunStrategy.ColdStart,
    launchCount: 15,
    warmupCount: 0,
    iterationCount: 1)]
public class ColdStart : MediatorBenchmarkBase
{
    private ServiceProvider _provider = null!;

    private ICustomMediator _baseline = null!;
    private ICustomMediator _handlerInvokerCache = null!;
    private ICustomMediator _closurePipeline = null!;
    private ICustomMediator _reentrantPipeline = null!;
    private ICustomMediator _typedEntry = null!;
    private IMediatRMediator _mediatR = null!;

    private readonly TestData.CustomMediator.ColdStartTestRequest
        _customRequest = new();

    private readonly TestData.MediatrMediator.ColdStartTestRequest
        _mediatRRequest = new();

    [GlobalSetup]
    public void Setup()
    {
        base.GlobalSetup();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<
                TestData.MediatrMediator.SendRequestTestRequest>();
            cfg.Lifetime = ServiceLifetime.Singleton;
            cfg.LicenseKey = base.LicenseKey;
        });

        services.AddSingleton<
            Mediator.Core.Requests.IRequestHandler<
                TestData.CustomMediator.ColdStartTestRequest,
                int>,
            TestData.CustomMediator.ColdStartTestRequestHandler>();

        services.AddSingleton<
            MediatR.IRequestHandler<
                TestData.MediatrMediator.ColdStartTestRequest,
                int>,
            TestData.MediatrMediator.ColdStartTestRequestHandler>();

        _provider = services.BuildServiceProvider();

        _baseline =
            new Mediator.Baseline.MediatorBaseline(_provider);

        _handlerInvokerCache =
            new Mediator.HandlerInvokerCache.MediatorHandlerInvokerCache(_provider);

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
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _provider.Dispose();
    }

    [Benchmark(Baseline = true)]
    public Task<int> Baseline()
        => _baseline.SendAsync<int>(
            _customRequest,
            CancellationToken.None);

    [Benchmark]
    public Task<int> HandlerInvokerCache()
        => _handlerInvokerCache.SendAsync<int>(
            _customRequest,
            CancellationToken.None);

    [Benchmark]
    public Task<int> ClosurePipeline()
        => _closurePipeline.SendAsync<int>(
            _customRequest,
            CancellationToken.None);

    [Benchmark]
    public Task<int> ReentrantPipeline()
        => _reentrantPipeline.SendAsync<int>(
            _customRequest,
            CancellationToken.None);

    [Benchmark]
    public Task<int> TypedEntry()
        => _typedEntry.SendAsync<int>(
            _customRequest,
            CancellationToken.None);

    [Benchmark]
    public Task<int> MediatR()
        => _mediatR.Send(
            _mediatRRequest,
            CancellationToken.None);
}
