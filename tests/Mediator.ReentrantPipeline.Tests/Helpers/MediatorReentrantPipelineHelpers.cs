namespace Mediator.ReentrantPipeline.Tests.Helpers;

public static class MediatorReentrantPipelineHelpers
{
    public static MediatorReentrantPipeline CreateMediator(
        IServiceProvider serviceProvider)
    {
        return new MediatorReentrantPipeline(
            serviceProvider,
            new RequestHandlerInvokerCache(),
            new PipelineFactory());
    }
}