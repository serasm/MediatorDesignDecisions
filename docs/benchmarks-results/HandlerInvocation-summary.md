# HandlerInvocation Benchmark Summary

Results of the `HandlerInvocation` benchmark aggregated over four independent runs (First, Second, Third, Fourth). It compares different ways of invoking a handler. Full per-run reports are linked at the bottom.

## Environment

| Item | Value |
|------|-------|
| BenchmarkDotNet | v0.15.8 |
| OS | Linux CachyOS |
| CPU | AMD Ryzen AI 9 HX 370 w/ Radeon 890M (12 physical / 24 logical cores) |
| Runtime | .NET 10.0.14, X64 RyuJIT x86-64-v4 |
| SDK | .NET SDK 10.0.114 |
| Job settings | `IterationCount=30`, `LaunchCount=5`, `WarmupCount=10` |
| Reference method | `DirectViaInterface` |

All four runs used the same hardware, runtime and job configuration, so the numbers are directly comparable.

## Results

`Mean` values are in nanoseconds. `Avg` is the arithmetic mean of the four run means. `Ratio` is `Avg` divided by the `DirectViaInterface` `Avg`. `Allocated` was identical in all runs.

| Method | First | Second | Third | Fourth | Avg | Ratio | Allocated | Alloc Ratio |
|--------|------:|-------:|------:|-------:|----:|------:|----------:|------------:|
| DirectViaInterface | 3.54 | 3.50 | 3.50 | 3.48 | **3.51** | 1.00 | 72 B | 1.00 |
| Direct | 3.34 | 3.30 | 3.29 | 3.35 | **3.32** | 0.95 | 72 B | 1.00 |
| InvokeWithExpression | 5.73 | 5.79 | 5.75 | 5.92 | **5.80** | 1.65 | 72 B | 1.00 |
| InvokeWithMethodInvoker | 12.58 * | 11.90 | 11.98 | 12.10 | **12.14** | 3.46 | 96 B | 1.33 |
| Reflection | 28.17 * | 25.16 | 25.17 | 25.51 | **26.00** | 7.42 | 136 B | 1.89 |

\* The First run shows higher noise for these two methods. `Reflection` has StdDev 4.6 ns and a median of 25.9 ns, and `InvokeWithMethodInvoker` has StdDev 0.93 ns and a median of 12.0 ns. Excluding the First run, the `Reflection` average is about 25.3 ns.

## Key Findings

1. **Direct calls are the fastest.** `Direct` (about 3.3 ns) and `DirectViaInterface` (about 3.5 ns) differ by roughly 0.2 ns (around 5%). `Direct` is ranked first and `DirectViaInterface` second in every run, but the absolute difference is tiny.

2. **`InvokeWithExpression` is the best non-direct option.** It costs about 2.3 ns more than `DirectViaInterface` (1.65x) and allocates the same 72 B.

3. **`InvokeWithMethodInvoker` is about 3.5x slower than the baseline** and allocates 96 B (1.33x). It is roughly 2.1x slower than `InvokeWithExpression`.

4. **`Reflection` is the slowest and allocates the most**: about 7.4x slower than the baseline (about 4.5x slower than `InvokeWithExpression`) and 136 B allocated (1.89x).

5. **Ranking is identical in all four runs**: `Direct` < `DirectViaInterface` < `InvokeWithExpression` < `InvokeWithMethodInvoker` < `Reflection`.

6. **Results are stable across runs.** Run-to-run variation of the mean is within about 3% for all methods except the First-run outliers noted above.

## Full Reports

- [First](first-test/HandlerInvocation-report-github.md)
- [Second](second-test/HandlerInvocation-report-github.md)
- [Third](third-test/HandlerInvocation-report-github.md)
- [Fourth](fourth-test/HandlerInvocation-report-github.md)
