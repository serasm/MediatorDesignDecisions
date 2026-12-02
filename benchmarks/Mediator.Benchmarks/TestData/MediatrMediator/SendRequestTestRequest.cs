using MediatR;

namespace Mediator.Benchmarks.TestData.MediatrMediator;

public sealed record SendRequestTestRequest() : IRequest<int>;

public sealed class SendRequestTestRequestHandler : IRequestHandler<SendRequestTestRequest, int>
{
    public Task<int> Handle(SendRequestTestRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(50);
    }
}