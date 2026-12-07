# ADR-005: Introduce TypedEntry

## Status

Accepted

## Context

Previous iterations focused on optimizing handler invocation and pipeline execution.

The project already contained:
- a reflection-based implementation
- cached handler invokers
- closure-based pipelines
- an experimental reentrant execution model

Benchmark results showed that most remaining overhead came from abstraction layers introduced by runtime dispatch and pipeline execution.

The next step was to investigate whether a strongly typed execution path could reduce that overhead further.

## Decision

Introduce request-specific dispatch entries.

Instead of resolving execution strategy for every request:

Plain Text
Request
→ handler metadata
→ pipeline execution
→ handler invocation

the mediator now creates a strongly typed entry once:

Plain Text
RequestType
→ RequestEntry<TResponse>

Each entry owns the complete execution strategy for a specific request/response pair.

Pipeline execution is delegated to a dedicated executor implementation.

The initial implementation uses:

C#
SharedIndexPipelineRunner

which advances pipeline execution through a shared integer index and a reusable delegate.

## Advantages
- Strongly typed execution path
- No reflection on hot paths
- Reduced dispatch overhead
- Reduced allocation pressure
- Excellent pipeline scalability
- Disadvantages
- Highest implementation complexity in the repository
- Multiple abstraction layers
- Greater architectural specialization
- More difficult to understand than ClosurePipeline
- Benchmark Results

TypedEntry consistently achieved:
- the highest throughput
- the lowest memory allocations
- the best scalability as pipeline count increased

It outperformed both ClosurePipeline and MediatR in all measured pipeline scenarios.

## Outcome

TypedEntry became the fastest implementation in the repository.

The experiment demonstrated that moving type resolution and execution strategy construction into dedicated request entries can significantly reduce mediator overhead.

The resulting architecture favors performance over simplicity and represents the final optimization stage explored in the project.