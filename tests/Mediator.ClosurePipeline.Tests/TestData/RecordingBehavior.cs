using Mediator.Core.Pipelines;

namespace Mediator.ClosurePipeline.Tests.TestData;

public sealed class RecordingBehavior(
    string name,
    List<string> executionOrder)
    : IPipelineBehavior<FirstTestRequest, int>
{
    public async Task<int> HandleAsync(
        FirstTestRequest request,
        CancellationToken cancellationToken,
        Func<Task<int>> next)
    {
        executionOrder.Add($"{name}:Before");

        var result = await next();

        executionOrder.Add($"{name}:After");

        return result;
    }
}