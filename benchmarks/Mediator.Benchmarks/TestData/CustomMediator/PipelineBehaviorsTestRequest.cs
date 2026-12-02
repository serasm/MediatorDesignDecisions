using Mediator.Core.Requests;

namespace Mediator.Benchmarks.TestData.CustomMediator;

public sealed record PipelineBehaviorsTestRequest() : IRequest<int>;

public sealed class PipelineBehaviorsTestRequestHandler : IRequestHandler<PipelineBehaviorsTestRequest, int>
{
    public Task<int> HandleAsync(PipelineBehaviorsTestRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(50);
    }
}