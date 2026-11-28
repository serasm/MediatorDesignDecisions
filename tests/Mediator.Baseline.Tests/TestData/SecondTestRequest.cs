using Mediator.Core.Requests;

namespace Mediator.Baseline.Tests.TestData;

internal sealed class SecondTestRequest : IRequest<string> {}

internal sealed class SecondTestRequestHandler
    : IRequestHandler<SecondTestRequest, string>
{
    public Task<string> HandleAsync(
        SecondTestRequest request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult("World");
    }
}