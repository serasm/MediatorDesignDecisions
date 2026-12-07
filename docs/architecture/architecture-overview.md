# Architecture Overview

The repository contains five mediator implementations that represent subsequent design iterations.

## Baseline

Goal:
Create the simplest possible mediator implementation.

Dispatch strategy:
Reflection.

Characteristics:

- Minimal code
- Minimal startup cost
- Slowest steady-state execution

## HandlerInvokerCache

Goal:
Remove repeated reflection costs.

Dispatch strategy:

- Reflection during cache creation
- Compiled expression delegates during execution

Characteristics:

- Largest performance gain
- Lowest steady-state overhead
- Additional cache layer

## ClosurePipeline

Goal:
Add MediatR-style pipeline behaviors.

Execution strategy:

- Nested delegate chain
- Closure-based Next() execution

Characteristics:

- Good throughput
- Low allocations
- Readable implementation

## ReentrantPipeline

Goal:
Experiment with an explicit execution model.

Execution strategy:

- Reentrant state object
- Explicit continuation handling

Characteristics:

- More explicit control flow
- Larger allocation footprint
- Slower than ClosurePipeline

## TypedEntry
Goal:
Eliminate runtime reflection and reduce pipeline overhead to the minimum possible level.

Execution strategy:

- Typed request entries
- Strongly typed dispatch path
- Shared-index pipeline execution
- Reflection only during creation

Characteristics:

- Fastest implementation in the repository
- Lowest allocation footprint
- Best pipeline scalability
- Most specialized design

## Final Conclusion

The project gradually evolded from a reflection-based mediator to strongly typed dispatch models.

Benchmark results show three major milestones:
1. HandlerInvokerCache removes most reflection overhead
2. ClosurePipeline introduces efficient behavior pipelines
3. TypedEntry achieves the best overall balance between throughput, allocation and scalability

There is no single universally best implementation.

For simple request dispatching, HandlerInvokerCache remains an effective optimization.

If runtime performance is the primary objective, TypedEntry is the strongest choice.

If maintainability, readability and architectural simplicity are more important, ClosurePipeline provides the best overall trade-off.
