# ADR-004: Introduce ReentrantPipeline

## Status

Accepted

## Context

ClosurePipeline already provided pipeline behavior support and produced good benchmark results.

However, its execution model relied on compiler-generated closures and a delegate chain built around a captured `Next()` function.

At the time it was unclear whether the closure-based approach was the most efficient solution.

The assumption was that making execution state explicit could potentially:

- reduce closure-related allocations
- make execution flow easier to reason about
- improve throughput for deep pipeline chains
- simplify debugging of pipeline execution

The goal of this iteration was not to add functionality but to evaluate an alternative execution model.

## Decision

Introduce a reentrant pipeline implementation where execution state is stored explicitly inside a dedicated state object.

Instead of relying on a captured closure:

```csharp
Task<TResponse> Next()
{
    index++;

    return ...
}
```

execution is represented through explicit state transitions:

```csharp
new Next(this, index + 1).Invoke
```

The active request, handler, cancellation token and current pipeline position are stored in a dedicated `Call<TRequest, TResponse>` object.

Each pipeline behavior advances execution by invoking the next continuation.

## Expected Outcome

The expectation was that explicit state management could outperform the closure-based implementation by:

- reducing compiler-generated infrastructure
- reducing allocations
- providing more predictable execution flow

## Advantages

- Explicit execution flow
- Explicit state handling
- Easier to inspect during debugging
- Execution state is represented directly in code rather than compiler-generated closure objects

## Disadvantages

- Higher implementation complexity
- More moving parts
- Additional object creation
- Harder to understand than the closure-based implementation

## Benchmark Results

The benchmarks did not confirm the original hypothesis.

Compared to ClosurePipeline:

- Throughput was consistently lower
- Memory allocations were consistently higher
- The performance gap increased as the number of pipeline behaviors increased

## Outcome

The experiment demonstrated that replacing closures with explicit continuation objects does not automatically improve performance.

In practice, ClosurePipeline achieved better throughput while allocating less memory.

The primary value of ReentrantPipeline is educational:
- documenting an alternative execution strategy
- validating performance assumptions through measurement
- highlighting the importance of benchmarking before adopting a more complex design

The findings from this experiment influenced later iterations of the project, particularly the search for pipeline execution models that could improve performance without introducing additional continuation objects.