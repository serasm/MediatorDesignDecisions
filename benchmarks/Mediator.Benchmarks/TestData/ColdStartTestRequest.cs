using Mediator.Core.Requests;

namespace Mediator.Benchmarks.TestData;

public sealed record ColdStartTestRequest() : IRequest<int>;

public sealed class ColdStartTestRequestHandler : IRequestHandler<ColdStartTestRequest, int>
{
    public Task<int> HandleAsync(ColdStartTestRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(50);
    }
}