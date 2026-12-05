using Mediator.Core.Requests;

namespace Mediator.TypedEntry;

public sealed class RequestEntryFactory : IRequestEntryFactory
{
    private readonly Type _executorDefinition;

    public RequestEntryFactory() : this(typeof(SharedIndexPipelineExecutor<,>))
    {
    }

    public RequestEntryFactory(Type executorDefinition)
    {
        ArgumentNullException.ThrowIfNull(executorDefinition);

        if (!executorDefinition.IsGenericTypeDefinition
            || executorDefinition.GetGenericArguments().Length != 2)
        {
            throw new ArgumentException(
                "Executor must be an open generic type with two type parameters (TRequest, TResponse).",
                nameof(executorDefinition));
        }

        _executorDefinition = executorDefinition;
    }

    public RequestEntry<TResponse> Create<TResponse>(Type requestType)
    {
        var responseType = typeof(TResponse);

        var executor = Activator.CreateInstance(
            _executorDefinition.MakeGenericType(requestType, responseType))!;

        var entryType = typeof(TypedRequestEntry<,>).MakeGenericType(requestType, responseType);

        return (RequestEntry<TResponse>)Activator.CreateInstance(entryType, executor)!;
    }
}