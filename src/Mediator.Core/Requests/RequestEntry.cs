namespace Mediator.Core.Requests;

public abstract class RequestEntry<TResponse>
{
    public abstract Task<TResponse> SendAsync(
        IServiceProvider serviceProvider,
        IRequest<TResponse> request,
        CancellationToken cancellationToken);
}