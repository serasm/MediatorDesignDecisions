using Mediator.Core.Pipelines;
using Mediator.Core.Requests;

namespace Mediator.ColdStartLab;

public sealed record LabRequest(int Value) : IRequest<int>;

public sealed class LabHandler : IRequestHandler<LabRequest, int>
{
    public Task<int> HandleAsync(LabRequest request, CancellationToken cancellationToken)
        => Task.FromResult(request.Value);
}

public sealed class LabBehavior : IPipelineBehavior<LabRequest, int>
{
    public Task<int> HandleAsync(LabRequest request, CancellationToken cancellationToken, Func<Task<int>> next)
        => next();
}