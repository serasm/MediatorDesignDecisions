using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ICustomMediator = Mediator.Core.IMediator;
using IMediatRMediator = MediatR.IMediator;

namespace Mediator.Benchmarks.Benchmarks;

[MemoryDiagnoser]
[RankColumn]
[SimpleJob(warmupCount: 8, iterationCount: 25, launchCount: 5)]
public class SendRequest : MediatorBenchmarkBase
{
    [Params(
        ServiceLifetime.Singleton,
        ServiceLifetime.Scoped,
        ServiceLifetime.Transient)]
    public ServiceLifetime HandlerLifetime { get; set; }

    private ServiceProvider _rootProvider = null!;
    private IServiceScope? _scope;

    private ICustomMediator _baseline = null!;
    private ICustomMediator _handlerInvokerCache = null!;
    private ICustomMediator _closurePipeline = null!;
    private ICustomMediator _reentrantPipeline = null!;
    private ICustomMediator _typedEntry = null!;
    private IMediatRMediator _mediatR = null!;

    private Mediator.Core.Requests.IRequestHandler<
        TestData.CustomMediator.SendRequestTestRequest,
        int> _handlerViaInterface = null!;

    private readonly TestData.CustomMediator.SendRequestTestRequest
        _customRequest = new();

    private readonly TestData.MediatrMediator.SendRequestTestRequest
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
            cfg.Lifetime = HandlerLifetime;
            cfg.LicenseKey = base.LicenseKey;
        });

        services.Add(
            new ServiceDescriptor(
                typeof(Mediator.Core.Requests.IRequestHandler<
                    TestData.CustomMediator.SendRequestTestRequest,
                    int>),
                typeof(TestData.CustomMediator.SendRequestTestRequestHandler),
                HandlerLifetime));

        services.Add(
            new ServiceDescriptor(
                typeof(MediatR.IRequestHandler<
                    TestData.MediatrMediator.SendRequestTestRequest,
                    int>),
                typeof(TestData.MediatrMediator.SendRequestTestRequestHandler),
                HandlerLifetime));

        _rootProvider = services.BuildServiceProvider();

        IServiceProvider provider = _rootProvider;

        if (HandlerLifetime == ServiceLifetime.Scoped)
        {
            _scope = _rootProvider.CreateScope();
            provider = _scope.ServiceProvider;
        }

        _baseline =
            new Mediator.Baseline.MediatorBaseline(provider);

        _handlerInvokerCache =
            new Mediator.HandlerInvokerCache.MediatorHandlerInvokerCache(provider);

        _closurePipeline =
            new Mediator.ClosurePipeline.MediatorClosurePipeline(
                provider,
                new Mediator.ClosurePipeline.RequestHandlerInvokerCache(),
                new Mediator.ClosurePipeline.PipelineFactory());

        _reentrantPipeline =
            new Mediator.ReentrantPipeline.MediatorReentrantPipeline(
                provider,
                new Mediator.ReentrantPipeline.RequestHandlerInvokerCache(),
                new Mediator.ReentrantPipeline.PipelineFactory());

        _typedEntry =
            new Mediator.TypedEntry.MediatorTypedEntry(
                provider,
                new Mediator.TypedEntry.RequestEntryCache(
                    new Mediator.TypedEntry.RequestEntryFactory()));

        _mediatR = provider.GetRequiredService<IMediatRMediator>();

        _handlerViaInterface =
            new TestData.CustomMediator.SendRequestTestRequestHandler();

        // Warmup

        _handlerInvokerCache
            .SendAsync(_customRequest, CancellationToken.None)
            .GetAwaiter()
            .GetResult();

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
        _scope?.Dispose();
        _rootProvider.Dispose();
    }

    [Benchmark(Baseline = true)]
    public Task<int> Baseline()
        => _baseline.SendAsync(
            _customRequest,
            CancellationToken.None);

    [Benchmark]
    public Task<int> HandlerInvokerCache()
        => _handlerInvokerCache.SendAsync(
            _customRequest,
            CancellationToken.None);

    [Benchmark]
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

    [Benchmark]
    public Task<int> DirectViaInterface()
        => _handlerViaInterface.HandleAsync(
            _customRequest,
            CancellationToken.None);

    [Benchmark]
    public async Task<int> ScopeOnly()
    {
        using var scope = _rootProvider.CreateScope();

        var handler =
            scope.ServiceProvider.GetRequiredService<
                Mediator.Core.Requests.IRequestHandler<
                    TestData.CustomMediator.SendRequestTestRequest,
                    int>>();

        return await handler.HandleAsync(
            _customRequest,
            CancellationToken.None);
    }
}