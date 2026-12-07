using Mediator.Comparison.Tests.Extensions;
using Mediator.Comparison.Tests.TestData;
using Mediator.Core;
using Mediator.Core.Pipelines;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.Comparison.Tests;

public abstract class PipelineContractTests : MediatorTestBase
{
    [Fact]
    public async Task SendAsync_RunsBehaviorsInRegistrationOrder_ThenHandler()
    {
        var log = new List<string>();
        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => { log.Add("handler"); return Task.FromResult(r.Value); })
            .AddBehavior<PingRequest>(async (r, _, next) => { log.Add("first:before"); var v = await next(); log.Add("first:after"); return v; })
            .AddBehavior<PingRequest>(async (r, _, next) => { log.Add("second:before"); var v = await next(); log.Add("second:after"); return v; });
        var mediator = Build(services);

        var result = await Send(mediator, new PingRequest(7));

        Assert.Equal(7, result);
        Assert.Equal(
            new[] { "first:before", "second:before", "handler", "second:after", "first:after" },
            log);
    }

    [Fact]
    public async Task SendAsync_WithBehaviors_WorksOnRepeatedCalls()
    {
        var behaviorRuns = 0;
        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value))
            .AddBehavior<PingRequest>((r, _, next) => { behaviorRuns++; return next(); });
        var mediator = Build(services);

        for (var i = 0; i < 5; i++)
            Assert.Equal(i, await Send(mediator, new PingRequest(i)));

        Assert.Equal(5, behaviorRuns);
    }

    [Fact]
    public async Task SendAsync_BehaviorCanShortCircuit_HandlerIsNotCalled()
    {
        var handlerCalls = 0;
        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => { handlerCalls++; return Task.FromResult(r.Value); })
            .AddBehavior<PingRequest>((r, _, next) => Task.FromResult(-1));
        var mediator = Build(services);

        Assert.Equal(-1, await Send(mediator, new PingRequest(1)));
        Assert.Equal(0, handlerCalls);
    }

    [Fact]
    public async Task SendAsync_BehaviorThrows_ExceptionPropagates()
    {
        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value))
            .AddBehavior<PingRequest>((r, _, next) => throw new InvalidOperationException("boom"));
        var mediator = Build(services);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await Send(mediator, new PingRequest(1)));
        Assert.Equal("boom", ex.Message);
    }

    [Fact]
    public async Task SendAsync_PassesCancellationTokenToBehaviorsAndHandler()
    {
        using var cts = new CancellationTokenSource();
        var behaviorToken = CancellationToken.None;
        var handlerToken = CancellationToken.None;

        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, ct) => { handlerToken = ct; return Task.FromResult(r.Value); })
            .AddBehavior<PingRequest>((r, ct, next) => { behaviorToken = ct; return next(); });
        var mediator = Build(services);

        await Send(mediator, new PingRequest(1), cts.Token);

        Assert.Equal(cts.Token, behaviorToken);
        Assert.Equal(cts.Token, handlerToken);
    }

    [Fact]
    public async Task SendAsync_BehaviorsOfOneRequestType_DoNotLeakToAnother()
    {
        var log = new List<string>();
        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value))
            .AddHandler<OtherRequest>((r, _) => Task.FromResult(r.Value * 2))
            .AddBehavior<PingRequest>((r, _, next) => { log.Add("ping-behavior"); return next(); });
        var mediator = Build(services);

        Assert.Equal(10, await Send(mediator, new OtherRequest(5)));
        Assert.Empty(log);

        await Send(mediator, new PingRequest(1));
        Assert.Equal(new[] { "ping-behavior" }, log);
    }

    [Fact]
    public async Task SendAsync_TransientBehaviors_AreResolvedOnEveryCall()
    {
        var created = 0;
        var services = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value))
            .AddTransient<IPipelineBehavior<PingRequest, int>>(_ =>
            {
                created++;
                return new DelegateBehavior<PingRequest, int>((r, ct, next) => next());
            });
        var mediator = Build(services);

        for (var i = 0; i < 3; i++)
            await Send(mediator, new PingRequest(i));

        Assert.Equal(3, created);
    }
}

public sealed class ClosurePipelinePipelineContractTests : PipelineContractTests
{
    protected override IMediator CreateMediator(IServiceProvider provider) => MediatorVariants.ClosurePipeline(provider);
}

public sealed class ReentrantPipelinePipelineContractTests : PipelineContractTests
{
    protected override IMediator CreateMediator(IServiceProvider provider) => MediatorVariants.ReentrantPipeline(provider);
}

public sealed class TypedEntryPipelineContractTests : PipelineContractTests
{
    protected override IMediator CreateMediator(IServiceProvider provider) => MediatorVariants.TypedEntry(provider);
}