using Mediator.Core;

namespace Mediator.Comparison.Tests;

internal static class MediatorVariants
{
    public static IMediator Baseline(IServiceProvider provider)
        => new Mediator.Baseline.MediatorBaseline(provider);

    public static IMediator HandlerInvokerCache(IServiceProvider provider)
        => new Mediator.HandlerInvokerCache.MediatorHandlerInvokerCache(provider);

    public static IMediator ClosurePipeline(IServiceProvider provider)
        => new Mediator.ClosurePipeline.MediatorClosurePipeline(
            provider,
            new Mediator.ClosurePipeline.RequestHandlerInvokerCache(),
            new Mediator.ClosurePipeline.PipelineFactory());

    public static IMediator ReentrantPipeline(IServiceProvider provider)
        => new Mediator.ReentrantPipeline.MediatorReentrantPipeline(
            provider,
            new Mediator.ReentrantPipeline.RequestHandlerInvokerCache(),
            new Mediator.ReentrantPipeline.PipelineFactory());

    public static IMediator TypedEntry(IServiceProvider provider)
        => new Mediator.TypedEntry.MediatorTypedEntry(
            provider,
            new Mediator.TypedEntry.RequestEntryCache(new Mediator.TypedEntry.RequestEntryFactory()));
}