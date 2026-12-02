using Mediator.Core.Requests;

namespace Mediator.Benchmarks.TestData.CustomMediator;

public sealed record HandlerInvocationTestRequest() : IRequest<int>;

public sealed class HandlerInvocationTestRequestHandler : IRequestHandler<HandlerInvocationTestRequest, int>
{
    public Task<int> HandleAsync(HandlerInvocationTestRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(50);
    }
}