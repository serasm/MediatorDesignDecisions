using System.Collections.Concurrent;
using Mediator.Core.Pipelines;
using Mediator.Core.Requests;
using Mediator.TypedEntry.Tests.Extensions;
using Mediator.TypedEntry.Tests.TestData;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.TypedEntry.Tests;

public sealed class TypedEntryMediatorTests : IDisposable
{
    private readonly List<IDisposable> _disposables = new();

    private (MediatorTypedEntry Mediator, CountingServiceProvider Provider) Create(
        IServiceCollection services,
        IRequestEntryFactory? factory = null)
    {
        var root = services.BuildServiceProvider();
        _disposables.Add(root);

        var provider = new CountingServiceProvider(root);
        var mediator = new MediatorTypedEntry(provider, new RequestEntryCache(factory ?? new RequestEntryFactory()));
        return (mediator, provider);
    }

    public void Dispose()
    {
        foreach (var disposable in _disposables)
            disposable.Dispose();
    }

    private static readonly Type BehaviorsServiceType = typeof(IEnumerable<IPipelineBehavior<PingRequest, int>>);

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        var cache = new RequestEntryCache(new RequestEntryFactory());
        using var provider = new ServiceCollection().BuildServiceProvider();

        Assert.Throws<ArgumentNullException>(() => new MediatorTypedEntry(null!, cache));
        Assert.Throws<ArgumentNullException>(() => new MediatorTypedEntry(provider, null!));
    }

    [Fact]
    public void SendAsync_NullRequest_ThrowsSynchronously()
    {
        var (mediator, _) = Create(new ServiceCollection());

        Assert.Throws<ArgumentNullException>(() => { _ = mediator.SendAsync<int>(null!); });
    }

    [Fact]
    public void SendAsync_HandlerNotRegistered_ThrowsSynchronously()
    {
        var (mediator, _) = Create(new ServiceCollection());

        Assert.Throws<InvalidOperationException>(() => { _ = mediator.SendAsync(new NoHandlerRequest()); });
    }

    [Fact]
    public async Task WithoutBehaviors_BehaviorsAreResolvedOnlyOnce()
    {
        var (mediator, provider) = Create(new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value)));

        for (var i = 0; i < 5; i++)
            await mediator.SendAsync(new PingRequest(i));

        Assert.Equal(1, provider.CallsFor(BehaviorsServiceType));
    }

    [Fact]
    public async Task WithBehaviors_BehaviorsAreResolvedOnEveryCall()
    {
        var (mediator, provider) = Create(new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value))
            .AddBehavior<PingRequest>((r, _, next) => next()));

        for (var i = 0; i < 5; i++)
            await mediator.SendAsync(new PingRequest(i));

        Assert.Equal(5, provider.CallsFor(BehaviorsServiceType));
    }

    [Fact]
    public async Task SeparateCaches_DoNotShareTheNoBehaviorsFlag()
    {
        var withoutBehaviors = Create(new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value))).Mediator;

        var behaviorRuns = 0;
        var withBehaviors = Create(new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value))
            .AddBehavior<PingRequest>((r, _, next) => { behaviorRuns++; return next(); })).Mediator;

        await withoutBehaviors.SendAsync(new PingRequest(1));   // sets the flag in its own cache
        await withBehaviors.SendAsync(new PingRequest(1));

        Assert.Equal(1, behaviorRuns);
    }

    [Fact]
    public async Task CustomExecutor_IsNotCalled_WhenNoBehaviorsAreRegistered()
    {
        SpyExecutor<SpyRequest, int>.Calls = 0;
        var (mediator, _) = Create(
            new ServiceCollection().AddHandler<SpyRequest>((r, _) => Task.FromResult(1)),
            new RequestEntryFactory(typeof(SpyExecutor<,>)));

        for (var i = 0; i < 3; i++)
            Assert.Equal(1, await mediator.SendAsync(new SpyRequest()));

        Assert.Equal(0, SpyExecutor<SpyRequest, int>.Calls);
    }

    [Fact]
    public async Task CustomExecutor_IsCalledOncePerRequest_WhenBehaviorsExist()
    {
        SpyExecutor<SpyRequest, int>.Calls = 0;
        var (mediator, _) = Create(
            new ServiceCollection()
                .AddHandler<SpyRequest>((r, _) => Task.FromResult(1))
                .AddBehavior<SpyRequest>((r, _, next) => next()),
            new RequestEntryFactory(typeof(SpyExecutor<,>)));

        for (var i = 0; i < 3; i++)
            Assert.Equal(1, await mediator.SendAsync(new SpyRequest()));

        Assert.Equal(3, SpyExecutor<SpyRequest, int>.Calls);
    }

    [Fact]
    public async Task SharedIndexExecutor_BehaviorCallingNextTwice_DoesNotRerunInnerBehaviors()
    {
        var handlerCalls = 0;
        var innerCalls = 0;
        var (mediator, _) = Create(new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => { handlerCalls++; return Task.FromResult(r.Value); })
            .AddBehavior<PingRequest>(async (r, _, next) => { await next(); return await next(); })   // "retry"
            .AddBehavior<PingRequest>(async (r, _, next) => { innerCalls++; return await next(); }));

        await mediator.SendAsync(new PingRequest(1));

        Assert.Equal(2, handlerCalls);
        Assert.Equal(1, innerCalls);
    }
}

internal sealed class CountingServiceProvider : IServiceProvider
{
    private readonly IServiceProvider _inner;
    private readonly ConcurrentDictionary<Type, int> _calls = new();

    public CountingServiceProvider(IServiceProvider inner) => _inner = inner;

    public int CallsFor(Type serviceType) => _calls.TryGetValue(serviceType, out var n) ? n : 0;

    public object? GetService(Type serviceType)
    {
        _calls.AddOrUpdate(serviceType, 1, (_, n) => n + 1);
        return _inner.GetService(serviceType);
    }
}

public sealed class SpyExecutor<TRequest, TResponse> : IPipelineExecutor<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public static int Calls;

    public Task<TResponse> Execute(
        IPipelineBehavior<TRequest, TResponse>[] behaviors,
        IRequestHandler<TRequest, TResponse> handler,
        TRequest request,
        CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref Calls);
        return new SharedIndexPipelineExecutor<TRequest, TResponse>()
            .Execute(behaviors, handler, request, cancellationToken);
    }
}