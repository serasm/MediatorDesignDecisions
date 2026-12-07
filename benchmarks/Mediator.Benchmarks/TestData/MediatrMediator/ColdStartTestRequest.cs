using MediatR;

namespace Mediator.Benchmarks.TestData.MediatrMediator;

public sealed record ColdStartTestRequest() : IRequest<int>;

public sealed class ColdStartTestRequestHandler : IRequestHandler<ColdStartTestRequest, int>
{
    public Task<int> Handle(ColdStartTestRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(50);
    }
}