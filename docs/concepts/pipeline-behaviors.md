# Pipeline Behaviors

Pipeline behaviors are middleware-like components executed before and/or after a request handler.

They allow cross-cutting concerns to be implemented independently from business logic.

Common examples:

- Validation
- Logging
- Telemetry
- Authorization
- Transactions
- Exception handling

## Conceptual Flow

```mermaid
flowchart LR
    Req["Request"] --> P1["Pipeline 1"]
    P1 --> P2["Pipeline 2"]
    P2 --> P3["Pipeline 3"]
    P3 --> H["Handler"]
```

Each pipeline receives a delegate representing the next step in the chain.

Example:

```csharp
public interface IPipelineBehavior<TRequest, TResponse>
{
    Task<TResponse> HandleAsync(
        TRequest request,
        CancellationToken cancellationToken,
        Func<Task<TResponse>> next);
}
```

## Project Implementations

This project contains two different pipeline execution strategies:

### ClosurePipeline

Uses nested delegates and closures.

Advantages:

- Simple implementation
- Lower allocations
- Better benchmark results

Disadvantages:

- Relies on compiler-generated closure objects

### ReentrantPipeline

Uses explicit continuation objects.

Advantages:

- Makes execution flow explicit
- Easier to reason about state transitions

Disadvantages:

- Additional object allocations
- Worse benchmark results

## Lessons

An explicit execution model is not automatically faster.

The ClosurePipeline implementation consistently outperformed ReentrantPipeline in every benchmark scenario involving multiple pipeline behaviors.
