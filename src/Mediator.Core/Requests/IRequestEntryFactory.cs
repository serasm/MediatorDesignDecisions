namespace Mediator.Core.Requests;

public interface IRequestEntryFactory
{
    RequestEntry<TResponse> Create<TResponse>(Type requestType);
}