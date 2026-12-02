using MediatR;

namespace Mediator.Benchmarks.TestData.MediatrMediator;

public sealed record HandlerInvocationTestRequest() : IRequest<int>;

public sealed class HandlerInvocationTestRequestHandler : IRequestHandler<HandlerInvocationTestRequest, int>
{
    public Task<int> Handle(HandlerInvocationTestRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(50);
    }
}