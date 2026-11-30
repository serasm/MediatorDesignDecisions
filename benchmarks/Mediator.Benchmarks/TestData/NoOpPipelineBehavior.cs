using Mediator.Core.Pipelines;

namespace Mediator.Benchmarks.TestData;

public sealed class NoOpPipelineBehavior
    : IPipelineBehavior<PipelineBehaviorsTestRequest, int>
{
    public Task<int> HandleAsync(
        PipelineBehaviorsTestRequest request,
        CancellationToken cancellationToken,
        Func<Task<int>> next)
    {
        return next();
    }
}