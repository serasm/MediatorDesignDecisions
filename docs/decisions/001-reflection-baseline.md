# ADR-001: Reflection-Based Baseline

## Status

Accepted

## Context

The project started as an exploration of mediator internals.

Before introducing optimizations it was necessary to establish a baseline implementation.

The simplest implementation was one based entirely on reflection.

## Decision

Use reflection for:

- Handler type resolution
- Method lookup
- Handler invocation

Example:

```csharp
var result = handleMethod.Invoke(
    handler,
    new object[] { request, cancellationToken });
```

## Advantages

- Minimal implementation complexity
- Easily understandable
- Serves as a reference point for future optimizations

## Disadvantages

- Reflection cost paid on every request
- Additional allocations
- Poor steady-state performance

## Outcome

The implementation became the benchmark baseline used to evaluate all later optimizations.
