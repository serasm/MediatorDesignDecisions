# Lessons Learned

## Optimize only after measurement

Most improvements came from evidence, not assumptions.

## Caching delivered the highest ROI

HandlerInvokerCache produced the largest overall improvement.

## Engineering intuition can be wrong

ReentrantPipeline was expected to outperform ClosurePipeline.

Benchmark results showed the opposite.

## Startup and throughput are different optimization targets

Baseline wins cold-start benchmarks.

Other implementations dominate steady-state execution.

## Simplicity scales surprisingly far

The simplest optimized solution remained the most cost-effective one.
