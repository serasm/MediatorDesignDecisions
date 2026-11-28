using Mediator.Core.Requests;

namespace Mediator.ClosurePipeline.Tests.TestData;

public record DualTestRequest : IRequest<int>, IRequest<string>;

public sealed class DualTestIntRequestHandler : IRequestHandler<DualTestRequest, int>
{
    public Task<int> HandleAsync(DualTestRequest request, CancellationToken cancellationToken)
        => Task.FromResult(42);
}

public sealed class DualTestStringRequestHandler : IRequestHandler<DualTestRequest, string>
{
    public Task<string> HandleAsync(DualTestRequest request, CancellationToken cancellationToken)
        => Task.FromResult("42");
}