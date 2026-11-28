using Mediator.Core.Requests;

namespace Mediator.HandlerInvokerCache.Tests.TestData;

public record ExceptionTestRequest(int value) : IRequest<int>;

public class ExceptionTestRequestHandler : IRequestHandler<ExceptionTestRequest, int>
{
    public Task<int> HandleAsync(ExceptionTestRequest query, CancellationToken cancellationToken)
    {
        throw new InvalidOperationException("Request test exception");
    }
}