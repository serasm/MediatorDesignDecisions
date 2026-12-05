using Mediator.Comparison.Tests.Extensions;
using Mediator.Comparison.Tests.TestData;
using Mediator.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.Comparison.Tests;

public abstract class CoreContractTests : MediatorTestBase
{
    [Theory]
    [InlineData(ServiceLifetime.Singleton)]
    [InlineData(ServiceLifetime.Scoped)]
    [InlineData(ServiceLifetime.Transient)]
    public async Task SendAsync_ReturnsHandlerResult(ServiceLifetime lifetime)
    {
        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value + 1), lifetime);
        var mediator = Build(services, scoped: lifetime == ServiceLifetime.Scoped);

        Assert.Equal(42, await Send(mediator, new PingRequest(41)));
    }

    [Fact]
    public async Task SendAsync_WorksOnRepeatedCalls()
    {
        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value));
        var mediator = Build(services);

        for (var i = 0; i < 5; i++)
            Assert.Equal(i, await Send(mediator, new PingRequest(i)));
    }

    [Fact]
    public async Task SendAsync_DifferentRequestTypes_AreRoutedToTheirOwnHandlers()
    {
        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value + 1))
            .AddHandler<OtherRequest>((r, _) => Task.FromResult(r.Value * 10));
        var mediator = Build(services);

        Assert.Equal(2, await Send(mediator, new PingRequest(1)));
        Assert.Equal(30, await Send(mediator, new OtherRequest(3)));
        Assert.Equal(3, await Send(mediator, new PingRequest(2)));   // after the entry/invoker was cached
    }

    [Fact]
    public async Task SendAsync_HandlerThrowsSynchronously_ExceptionPropagatesOnAwait()
    {
        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => throw new InvalidOperationException("sync"));
        var mediator = Build(services);

        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await Send(mediator, new PingRequest(1)));
    }

    [Fact]
    public async Task SendAsync_HandlerReturnsFaultedTask_ExceptionPropagatesOnAwait()
    {
        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromException<int>(new InvalidOperationException("faulted")));
        var mediator = Build(services);

        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await Send(mediator, new PingRequest(1)));
    }

    [Fact]
    public async Task SendAsync_HandlerNotRegistered_ThrowsInvalidOperation()
    {
        var mediator = Build(new ServiceCollection());

        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await Send(mediator, new NoHandlerRequest()));
    }

    [Fact]
    public async Task SendAsync_NullRequest_Throws()
    {
        var mediator = Build(new ServiceCollection());

        await Assert.ThrowsAnyAsync<Exception>(
            async () => await Send(mediator, null!));
    }

    [Fact]
    public async Task SendAsync_PassesCancellationTokenToHandler()
    {
        using var cts = new CancellationTokenSource();
        var handlerToken = CancellationToken.None;

        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, ct) => { handlerToken = ct; return Task.FromResult(r.Value); });
        var mediator = Build(services);

        await Send(mediator, new PingRequest(1), cts.Token);

        Assert.Equal(cts.Token, handlerToken);
    }
}

public sealed class BaselineCoreContractTests : CoreContractTests
{
    protected override IMediator CreateMediator(IServiceProvider provider) => MediatorVariants.Baseline(provider);
}

public sealed class HandlerInvokerCacheCoreContractTests : CoreContractTests
{
    protected override IMediator CreateMediator(IServiceProvider provider) => MediatorVariants.HandlerInvokerCache(provider);
}

public sealed class ClosurePipelineCoreContractTests : CoreContractTests
{
    protected override IMediator CreateMediator(IServiceProvider provider) => MediatorVariants.ClosurePipeline(provider);
}

public sealed class ReentrantPipelineCoreContractTests : CoreContractTests
{
    protected override IMediator CreateMediator(IServiceProvider provider) => MediatorVariants.ReentrantPipeline(provider);
}

public sealed class TypedEntryCoreContractTests : CoreContractTests
{
    protected override IMediator CreateMediator(IServiceProvider provider) => MediatorVariants.TypedEntry(provider);
}