# Pipeline Execution

The repository contains three different pipeline execution strategies.

All implementations execute behaviors in the same logical order:

P1 P2 P3 Handler

Execute them in order and allow each behavior to invoke the next step.

Result:
```mermaid
flowchart LR
    P1 --> P2
    P2 --> P3
    P3 --> H["Handler"]
```

The difference lies in how the "next" operation is represented and executed.

## ClosurePipeline
Uses a recursive closure:

Task Next()

The closure captures:
- current pipeline index
- request
- handler
- cancellation token

Advantages:
- Simple implementation
- Good performance
- Easy to understand

## ReentrantPipeline
Uses explicit execution objects:

Call<TRequest,TResponse> Next

State is stored inside dedicated objects rather than captured by a closure.

Advantages:
- Explicit control flow
- Easier to experiment with continuation mechanics

Disadvantages:
- More allocations
- Lower performance than ClosurePipeline

## TypedEntry
Uses SharedIndexPipelineRunner.

A single delegate instance is created:

_next = Next

Pipeline progression is controlled by a mutable integer index:

_index

Advantages:
- Lowest allocation cost
- Fastest execution
- Best scalability as pipeline count increases