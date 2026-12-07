# Mediator

A lightweight mediator implementation for .NET created as a learning project and performance experiment.

The purpose of this repository was to explore several runtime and architectural topics in practice:
1. Reflection-based dispatch
2. Expression tree compilation
3. Delegate caching
4. Pipeline execution strategies
5. Memory allocation patterns
6. Trade-offs between startup cost and steady-state performance

The project intentionally follows concepts popularized by MediatR because they are widely understood within the .NET ecosystem and provide a familiar foundation for experimentation.

---

## Motivation

This project started after I became interested in understanding what actually happens behind a mediator implementation.

Rather than treating reflection, expression trees and delegate caching as abstract concepts, I wanted to implement and benchmark them in a realistic scenario.

The mediator pattern was chosen because it naturally combines:
1. Runtime type resolution
2. Generic abstractions
3. Dependency injection
4. Pipeline composition
5. Request dispatching

The goal was not to create a new architectural pattern, but to better understand the implementation details and trade-offs behind one that is already widely used.

---

## Design Evolution

Several implementations were created and benchmarked independently.

### Baseline

A straightforward implementation based entirely on reflection.

For every request it:
1. Builds the handler type
2. Resolves the handler from DI
3. Locates the `HandleAsync` method
4. Invokes it through reflection

This serves as the reference implementation.

---

### HandlerInvokerCache

The first optimization.

Reflection is only used once per request type to build a compiled delegate using expression trees.

The compiled delegate is cached and reused for all subsequent requests.

Goals:
1. Eliminate repeated reflection
2. Reduce allocations
3. Improve dispatch throughput

---

### ClosurePipeline

Introduced support for pipeline behaviors.

Execution is implemented using a closure-based pipeline chain similar to the design commonly seen in MediatR.

Goals:
1. Preserve readability
2. Support extensibility
3. Maintain low overhead

---

### ReentrantPipeline

An alternative pipeline implementation.

Instead of recursively building closures, execution is modeled using explicit reentrant calls.

Goals:
1. Experiment with a different execution strategy
2. Compare maintainability and performance characteristics
3. Validate assumptions through benchmarking

---

### TypedEntry
The final optimization explored in the project.

Instead of resolving execution strategy on every request, the mediator creates and caches strongly-typed request entries.

Each entry owns the complete dispatch path for a specific request/response pair and can execute requests without reflection on the hot path.

Goals:
- Minimize runtime dispatch overhead
- Reduce memory allocations
- Improve pipeline scalability
- Explore the limits of strongly typed execution models

This implementation achieved the best benchmark results across most runtime scenarios.

---

## Key Findings

### Reflection is rarely the real problem

The reflection-based implementation is substantially slower during steady-state execution.

However, the biggest improvement did not come from eliminating reflection completely.

The majority of gains came from moving reflection work to initialization time and caching the resulting delegates.

---

### Delegate caching provides the largest return on investment

The single most impactful optimization was introducing a cache of compiled invocation delegates.

Compared to the reflection-based baseline:
1. Execution time improved by approximately 5x–9x
2. Allocations were significantly reduced
3. Additional implementation complexity remained relatively low

This optimization provided most of the achievable benefit.

---

### Performance intuition is not a substitute for measurement

The ReentrantPipeline implementation was created under the assumption that reducing closure usage might improve performance.

Benchmark results consistently showed the opposite.

The closure-based implementation was faster and allocated less memory as pipeline depth increased.

Without benchmarks this conclusion would have been easy to miss.

---

### Startup cost and throughput are different concerns

The optimized implementations outperform the reflection-based baseline during steady-state execution.

The baseline consistently wins during cold-start scenarios.

This project reinforced an important lesson:

> Optimizations often move costs rather than eliminate them.

---

### Complexity should justify itself

The fastest design was not the most sophisticated design.

The largest improvement came from a relatively small architectural change:
1. Compile once
2. Cache the result
3. Reuse aggressively

Additional layers of optimization produced increasingly smaller gains while increasing implementation complexity.

However, the TypedEntry experiment demonstrated that a more specialized architecture can still deliver measurable benefits when runtime throughput and allocation efficiency are the primary goals.

---

### Familiar abstractions have value

This project intentionally follows concepts familiar to MediatR users:
1. `IRequest<TResponse>`
2. `IRequestHandler<TRequest, TResponse>`
3. `IPipelineBehavior<TRequest, TResponse>`

The goal was never to invent a new mediator abstraction.

Using established concepts makes experimentation easier while keeping the implementation understandable to other .NET developers.

---

## Benchmark Results

Aggregated benchmark summaries:
- [Cold Start](docs/benchmarks-results/ColdStart-summary.md)
- [Handler Invocation](docs/benchmarks-results/HandlerInvocation-summary.md)
- [Pipeline Behaviors](docs/benchmarks-results/PipelineBehaviors-summary.md)
- [Send Request](docs/benchmarks-results/SendRequest-summary.md)

---

## Detailed Benchmark Reports

The repository also contains complete BenchmarkDotNet reports from multiple independent executions:
- `docs/benchmarks-results/first-test`
- `docs/benchmarks-results/second-test`
- `docs/benchmarks-results/third-test`
- `docs/benchmarks-results/fourth-test`

These reports contain the original BenchmarkDotNet output, statistics, distributions, allocation data and environment information.

---

## What This Project Is

- A learning project
- A performance experiment
- An exploration of reflection and expression trees
- An exploration of mediator implementation strategies

## What This Project Is Not

- A production-ready MediatR replacement
- A complete CQRS framework
- A claim that microbenchmark results should drive architecture decisions

The primary value of this repository is documenting the experiments, measurements and trade-offs encountered while building increasingly optimized mediator implementations.
