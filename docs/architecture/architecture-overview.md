# Architecture Overview

The repository contains four mediator implementations that represent subsequent design iterations.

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

## Final Conclusion

If pipeline behaviors are not required, HandlerInvokerCache provides the best balance between complexity and performance.

If pipeline behaviors are required, ClosurePipeline is the preferred implementation based on benchmark results.
