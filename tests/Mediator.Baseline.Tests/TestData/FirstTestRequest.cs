using Mediator.Core.Requests;

namespace Mediator.Baseline.Tests.TestData;

internal sealed class FirstTestRequest : IRequest<string>
{
    public int Value { get; init; }
}

internal sealed class FirstTestRequestHandler
    : IRequestHandler<FirstTestRequest, string>
{
    public Task<string> HandleAsync(
        FirstTestRequest request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult("Hello");
    }
}

internal sealed class CapturingFirstTestRequestHandler
    : IRequestHandler<FirstTestRequest, string>
{
    public FirstTestRequest? ReceivedRequest { get; private set; }

    public CancellationToken ReceivedCancellationToken { get; private set; }

    public Task<string> HandleAsync(
        FirstTestRequest request,
        CancellationToken cancellationToken)
    {
        ReceivedRequest = request;
        ReceivedCancellationToken = cancellationToken;

        return Task.FromResult("OK");
    }
}

internal sealed class ThrowingFirstTestRequestHandler
    : IRequestHandler<FirstTestRequest, string>
{
    public Task<string> HandleAsync(
        FirstTestRequest request,
        CancellationToken cancellationToken)
    {
        throw new InvalidOperationException("Handler failed.");
    }
}