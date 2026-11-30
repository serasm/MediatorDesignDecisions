# ColdStart Benchmark Summary

Results of the `ColdStart` benchmark aggregated over four independent runs (First, Second, Third, Fourth). Each measurement is a single cold invocation (no warmup, one iteration per launch), so it captures one-time costs such as JIT compilation and first-use initialization rather than steady-state performance. Full per-run reports are linked at the bottom.

## Environment

| Item | Value |
|------|-------|
| BenchmarkDotNet | v0.15.8 |
| OS | Linux CachyOS |
| CPU | AMD Ryzen AI 9 HX 370 w/ Radeon 890M (12 physical / 24 logical cores) |
| Runtime | .NET 10.0.14, X64 RyuJIT x86-64-v4 |
| SDK | .NET SDK 10.0.114 |
| Job settings | `RunStrategy=ColdStart`, `IterationCount=1`, `LaunchCount=15`, `WarmupCount=0` |
| Reference method | `Baseline` |

All four runs used the same hardware, runtime and job configuration, so the numbers are directly comparable. Note that values here are in **milliseconds**, unlike the steady-state benchmarks, which are in nanoseconds.

## Results

`Mean` values are in milliseconds. `Avg` is the arithmetic mean of the four run means. `Ratio` is `Avg` divided by the `Baseline` `Avg`. `Allocated` was identical in all runs.

| Method | First | Second | Third | Fourth | Avg | Ratio | Allocated | Alloc Ratio |
|--------|------:|-------:|------:|-------:|----:|------:|----------:|------------:|
| Baseline | 6.14 | 5.75 | 5.42 | 5.75 | **5.76** | 1.00 | 1,152 B | 1.00 |
| HandlerInvokerCache | 12.55 | 11.43 | 11.02 | 11.38 | **11.59** | 2.01 | 160 B | 0.14 |
| ClosurePipeline | 15.64 | 15.28 | 14.63 | 14.60 | **15.04** | 2.61 | 232 B | 0.20 |
| ReentrantPipeline | 15.24 | 15.06 | 15.27 | 14.91 | **15.12** | 2.62 | 232 B | 0.20 |

## Key Findings

1. **In a cold start, `Baseline` is the fastest variant** (about 5.8 ms), which is the opposite of the steady-state results. The optimized variants are about 2.0x to 2.6x slower on the first call, and likely pay for extra one-time setup (for example building caches or pipelines) that only amortizes over repeated calls.

2. **`HandlerInvokerCache` has the lowest cold-start cost of the optimized variants** (about 11.6 ms, 2.0x `Baseline`), roughly 3.5 ms faster than either pipeline variant.

3. **`ClosurePipeline` and `ReentrantPipeline` are indistinguishable** (about 15.0 ms vs 15.1 ms, ratio 2.61 vs 2.62). Their run-to-run differences are smaller than the measurement error.

4. **Allocations go the other way.** `Baseline` allocates 1,152 B, while `HandlerInvokerCache` allocates 160 B (0.14x) and both pipeline variants allocate 232 B (0.20x).

5. **Measurements are noisy.** Per-run StdDev ranges from about 0.4 ms to 2.7 ms, and `Ratio` carries a `RatioSD` of 0.09 to 0.56. Run-to-run variation of the mean reaches about 13% for `Baseline` and about 5-10% for the others. The ordering (`Baseline` < `HandlerInvokerCache` < pipeline variants) is the same in every run, but small differences should not be over-interpreted.

6. **Cold-start and steady-state results answer different questions.** Optimized variants win clearly on repeated calls, while `Baseline` wins on the very first call. Which matters more depends on whether startup latency or sustained throughput is the priority.

## Full Reports

- [First](first-test/ColdStart-report-github.md)
- [Second](second-test/ColdStart-report-github.md)
- [Third](third-test/ColdStart-report-github.md)
- [Fourth](fourth-test/ColdStart-report-github.md)
