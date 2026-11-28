using Mediator.Core.Requests;

namespace Mediator.ReentrantPipeline.Tests.TestData;

public sealed record SecondTestRequest(string Value) : IRequest<string>;

public sealed class SecondTestRequestHandler : IRequestHandler<SecondTestRequest, string>
{
    public Task<string> HandleAsync(
        SecondTestRequest request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult($"{request.Value} World");
    }
}