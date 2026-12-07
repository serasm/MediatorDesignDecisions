# ADR-003: Introduce ClosurePipeline

## Status

Accepted

## Context

The mediator needed support for pipeline behaviors similar to those used in MediatR.
A middleware-like execution chain was required.

## Decision

Implement pipeline execution using closures.

Core concept:

```csharp
Task<TResponse> Next()
{
    index++;

    return ...
}
```

The next step in the chain is represented by a captured delegate.

## Advantages

- Compact implementation
- Easy to understand
- Low allocation cost
- Strong benchmark results

## Disadvantages

- Relies on compiler-generated closures
- Less explicit execution model

## Outcome

ClosurePipeline became the first complete pipeline-enabled implementation in the project.

The design provided an excellent balance between:
- implementation simplicity
- maintainability
- runtime performance

Subsequent experiments demonstrated that the closure-based model was significantly more efficient than expected and remained competitive even against more specialized implementations.

ClosurePipeline became the reference point for all later pipeline experiments.
