namespace Mediator.ClosurePipeline.Tests.Helpers;

public static class MediatorClosurePipelineHelper
{
    public static MediatorClosurePipeline CreateMediator(
        IServiceProvider serviceProvider)
    {
        return new MediatorClosurePipeline(
            serviceProvider,
            new RequestHandlerInvokerCache(),
            new PipelineFactory());
    }
}