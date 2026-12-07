# ADR-002: Introduce HandlerInvokerCache

## Status

Accepted

## Context

The reflection-based implementation performs:

- Method lookup
- Invocation validation
- Runtime dispatch

on every request.

Benchmarks showed significant overhead.

## Decision

Generate strongly typed delegates using Expression Trees and cache them.

Example:

```csharp
Expression.Lambda<
    Func<object,
    IRequest<TResponse>,
    CancellationToken,
    Task<TResponse>>>
```

Compile once:

```csharp
lambda.Compile()
```

Cache forever:

```csharp
ConcurrentDictionary
```

## Alternatives Considered

### Reflection

Pros:

- Simpler

Cons:

- Repeated runtime overhead

### MethodInfo.Invoke

Pros:

- Flexible

Cons:

- Slowest approach measured

### Expression Trees

Pros:

- Compiled code
- Good balance of flexibility and performance

Cons:

- Higher cold-start cost

## Outcome

This optimization delivered the largest performance improvement in the project while maintaining reasonable complexity.
The benchmark results showed that removing repeated reflection had a significantly larger impact than any subsequent micro-optimizations explored later in the project.