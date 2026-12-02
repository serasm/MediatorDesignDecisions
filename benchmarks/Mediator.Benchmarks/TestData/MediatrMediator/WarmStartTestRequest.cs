using MediatR;

namespace Mediator.Benchmarks.TestData.MediatrMediator;

public sealed record WarmStartTestRequest() : IRequest<int>;

public sealed class WarmStartTestRequestHandler : IRequestHandler<WarmStartTestRequest, int>
{
    public Task<int> Handle(WarmStartTestRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(50);
    }
}