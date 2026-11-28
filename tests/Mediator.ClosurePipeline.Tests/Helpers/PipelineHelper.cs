using Mediator.ClosurePipeline.Tests.TestData;
using Mediator.Core.Requests;

namespace Mediator.ClosurePipeline.Tests.Helpers;

public static class PipelineHelper
{
    public static Func<
        IServiceProvider,
        object,
        IRequest<int>,
        CancellationToken,
        Task<int>> CreatePipeline(
        PipelineFactory factory,
        Func<object, IRequest<int>, CancellationToken, Task<int>> handlerInvoker)
    {
        return (Func<
            IServiceProvider,
            object,
            IRequest<int>,
            CancellationToken,
            Task<int>>)factory.GetOrAdd(
            typeof(FirstTestRequest),
            handlerInvoker);
    }
}