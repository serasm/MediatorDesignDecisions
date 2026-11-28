using Mediator.Core.Pipelines;

namespace Mediator.ClosurePipeline.Tests.TestData;

public sealed class CancellationTokenRecordingBehavior(
    Action<CancellationToken> recordToken)
    : IPipelineBehavior<FirstTestRequest, int>
{
    public Task<int> HandleAsync(
        FirstTestRequest request,
        CancellationToken cancellationToken,
        Func<Task<int>> next)
    {
        recordToken(cancellationToken);

        return next();
    }
}