using MediatR;

namespace Mediator.Benchmarks.TestData.MediatrMediator;

public sealed class NoOpPipelineBehavior
    : IPipelineBehavior<PipelineBehaviorsTestRequest, int>
{
    public Task<int> Handle(PipelineBehaviorsTestRequest request, RequestHandlerDelegate<int> next, CancellationToken cancellationToken)
    {
        return next(cancellationToken);
    }
}