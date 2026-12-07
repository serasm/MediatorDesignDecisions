using Mediator.Core.Requests;

namespace Mediator.Benchmarks.TestData.CustomMediator;

public sealed record SendRequestTestRequest() : IRequest<int>;

public sealed class SendRequestTestRequestHandler : IRequestHandler<SendRequestTestRequest, int>
{
    public Task<int> HandleAsync(SendRequestTestRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(50);
    }
}