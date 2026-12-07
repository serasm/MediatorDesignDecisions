using MediatR;

namespace Mediator.Benchmarks.TestData.MediatrMediator;

public sealed record PipelineBehaviorsTestRequest() : IRequest<int>;

public sealed class PipelineBehaviorsTestRequestHandler : IRequestHandler<PipelineBehaviorsTestRequest, int>
{
    public Task<int> Handle(PipelineBehaviorsTestRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(50);
    }
}