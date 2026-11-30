# Benchmark Analysis

## Purpose

The purpose of this document is not to repeat benchmark numbers.

Detailed benchmark data and aggregated summaries are available in the `benchmark-results` directory.

Instead, this document focuses on the architectural conclusions that can be drawn from the measurements.

---

## Benchmarking Philosophy

The goal of this project was never to build the fastest possible mediator.

The goal was to understand the performance characteristics of different implementation techniques and validate design assumptions through measurement.

Whenever an optimization was introduced, the question was not:

> "Can this be made faster?"

but rather:

> "Does the additional complexity justify itself?"

The benchmark suite exists to answer that question.

---

## Reflection Is Expensive On Hot Paths

The reflection-based baseline consistently produced the weakest steady-state results.

This was expected.

Reflection provides flexibility, but every invocation requires additional runtime work such as method dispatch and validation.

However, the project reinforced an important observation:

Reflection itself was not the real problem.

Repeated reflection was.

Moving reflection work into a one-time initialization path proved far more valuable than attempting to eliminate reflection entirely.

---

## Delegate Caching Delivered The Highest ROI

The most impactful optimization introduced during the project was the `HandlerInvokerCache`.

Compiled expression delegates were generated once and then reused for every subsequent request.

This optimization resulted in:

- Significant throughput improvements
- Lower memory allocations
- Minimal architectural complexity

Compared to all other changes introduced during the project, delegate caching provided the highest return on investment.

This became the most important optimization implemented in the repository.

---

## Most Performance Gains Came From Moving Work

A recurring pattern appeared throughout the benchmarks.

The fastest implementations did not necessarily perform less work overall.

Instead, they moved expensive work away from the hot path.

Examples include:

- Expression compilation
- Delegate generation
- Pipeline construction
- Type discovery

The cost still exists, but it is paid once and reused many times.

This distinction became especially visible when comparing cold-start benchmarks with steady-state execution.

---

## Startup Performance And Runtime Performance Are Different Problems

One of the most interesting findings was the contrast between cold-start and steady-state measurements.

The Reflection-based baseline consistently achieved the best cold-start results.

The optimized implementations incurred additional initialization costs due to:

- Expression compilation
- Cache population
- Pipeline construction

Once initialization was complete, the optimized versions significantly outperformed the baseline.

This demonstrates that startup latency and throughput should be treated as separate optimization targets.

Improving one does not automatically improve the other.

---

## Simplicity Scales Surprisingly Far

One of the original assumptions behind the project was that increasingly sophisticated implementations would continually improve performance.

The results did not support that assumption.

The largest improvement came relatively early through delegate caching.

Subsequent optimizations produced smaller gains while requiring additional infrastructure and complexity.

This reinforced a common engineering principle:

> The first optimization often provides most of the value.

---

## Explicit Execution Is Not Automatically Faster

The ReentrantPipeline implementation was created to evaluate an alternative execution strategy.

The expectation was that replacing closure-based execution with explicit state management could potentially:

- Reduce allocations
- Improve throughput
- Make execution flow easier to reason about

Benchmark results consistently contradicted this assumption.

ClosurePipeline outperformed ReentrantPipeline in every scenario involving pipeline behaviors and remained more memory efficient as pipeline depth increased.

This was one of the most valuable findings of the project because it challenged a reasonable engineering assumption.

Without benchmarking, the opposite conclusion might have been accepted.

---

## Benchmarks Validate Decisions

One of the primary lessons learned throughout the project is that benchmarks are much better at validating decisions than generating them.

Benchmarks can answer questions such as:

- Is this optimization faster?
- Does this change reduce allocations?
- What is the startup cost?
- Does the implementation scale?

Benchmarks cannot determine:

- Whether additional complexity is worthwhile
- Whether an architecture is maintainable
- Whether a design is understandable by future contributors

Those remain engineering decisions.

Measurements provide data.

Engineers provide judgment.

---

## Final Takeaways

The project reinforced several principles:

1. Measure before optimizing.
2. Benchmark assumptions instead of trusting intuition.
3. Prefer simple optimizations first.
4. Moving work is often easier than removing work.
5. Startup cost and throughput should be evaluated independently.
6. Complexity should justify itself through measurable value.
7. Familiar patterns can coexist with highly optimized implementations.
8. A benchmark result is data, not a decision.

The most valuable outcome of this project was not the final mediator implementation.

It was gaining a deeper understanding of how reflection, expression trees, delegate caching, dependency injection, and pipeline composition interact inside a real .NET application.
