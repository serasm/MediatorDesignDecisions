using Mediator.Core.Requests;

namespace Mediator.Benchmarks.TestData.CustomMediator;

public sealed record WarmStartTestRequest() : IRequest<int>;

public sealed class WarmStartTestRequestHandler : IRequestHandler<WarmStartTestRequest, int>
{
    public Task<int> HandleAsync(WarmStartTestRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(50);
    }
}