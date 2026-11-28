using Mediator.Core.Requests;

namespace Mediator.ReentrantPipeline.Tests.TestData;

public sealed record FirstTestRequest(int Value) : IRequest<int>;

public sealed class FirstTestRequestHandler
    : IRequestHandler<FirstTestRequest, int>
{
    public CancellationToken ReceivedCancellationToken { get; private set; }

    public Task<int> HandleAsync(
        FirstTestRequest request,
        CancellationToken cancellationToken)
    {
        ReceivedCancellationToken = cancellationToken;

        return Task.FromResult(request.Value * 2);
    }
}