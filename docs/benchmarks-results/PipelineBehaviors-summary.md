# PipelineBehaviors Benchmark Summary

Results of the `PipelineBehaviors` benchmark aggregated over four independent runs (First, Second, Third, Fourth). It compares `PipelineOptimization` and `PipelineFactoryOptimization` for an increasing number of pipeline behaviors (`PipelineCount`). Full per-run reports are linked at the bottom.

## Environment

| Item | Value |
|------|-------|
| BenchmarkDotNet | v0.15.8 |
| OS | Linux CachyOS |
| CPU | AMD Ryzen AI 9 HX 370 w/ Radeon 890M (12 physical / 24 logical cores) |
| Runtime | .NET 10.0.14, X64 RyuJIT x86-64-v4 |
| SDK | .NET SDK 10.0.114 |
| Job settings | `IterationCount=25`, `LaunchCount=8`, `WarmupCount=5` |
| Baseline | `PipelineOptimization` (per `PipelineCount`) |

All four runs used the same hardware, runtime and job configuration, so the numbers are directly comparable.

## Results

`Mean` values are in nanoseconds. `Avg` is the arithmetic mean of the four run means. `Ratio` is the `Avg` of `PipelineFactoryOptimization` divided by the `Avg` of `PipelineOptimization` for the same `PipelineCount`. `Allocated` was identical in all runs.

### PipelineOptimization

| PipelineCount | First | Second | Third | Fourth | Avg | Allocated |
|--------------:|------:|-------:|------:|-------:|----:|----------:|
| 0 | 54.05 | 54.08 | 54.18 | 54.09 | **54.10** | 144 B |
| 1 | 73.71 | 73.71 | 72.72 | 74.72 | **73.72** | 328 B |
| 3 | 90.87 | 89.15 | 91.31 | 89.53 | **90.22** | 520 B |
| 10 | 159.41 | 158.36 | 158.32 | 157.73 | **158.46** | 1,192 B |
| 20 | 260.38 | 269.40 | 262.80 | 261.22 | **263.45** | 2,152 B |
| 50 | 548.45 | 548.11 | 552.30 | 543.27 | **548.03** | 5,032 B |
| 100 | 1,021.57 | 1,012.28 | 1,030.55 | 1,031.54 | **1,023.99** | 9,832 B |

### PipelineFactoryOptimization

| PipelineCount | First | Second | Third | Fourth | Avg | Ratio | Allocated | Alloc Ratio |
|--------------:|------:|-------:|------:|-------:|----:|------:|----------:|------------:|
| 0 | 53.53 | 52.53 | 52.55 | 53.80 | **53.10** | 0.98 | 144 B | 1.00 |
| 1 | 77.45 | 75.29 | 77.25 | 76.97 | **76.74** | 1.04 | 352 B | 1.07 |
| 3 | 100.11 | 100.90 | 100.91 | 101.11 | **100.76** | 1.12 | 608 B | 1.17 |
| 10 | 198.32 | 197.34 | 198.45 | 194.22 | **197.08** | 1.24 | 1,504 B | 1.26 |
| 20 | 343.21 | 352.88 | 344.82 | 346.57 | **346.87** | 1.32 | 2,784 B | 1.29 |
| 50 | 738.60 | 741.57 | 742.80 | 740.77 | **740.94** | 1.35 | 6,624 B | 1.32 |
| 100 | 1,436.73 | 1,433.78 | 1,425.13 | 1,405.90 | **1,425.39** | 1.39 | 13,024 B | 1.32 |

## Key Findings

1. **`PipelineOptimization` is faster and allocates less for every `PipelineCount` of 1 or more.** The gap grows with the number of pipelines: about 4% slower for `PipelineFactoryOptimization` at 1 pipeline, 12% at 3, 24% at 10, and 39% at 100.

2. **With 0 pipelines the two variants are effectively equal.** `PipelineFactoryOptimization` is about 1 ns faster on average (ratio 0.98), which is within run-to-run noise (RatioSD 0.03-0.04), and both allocate 144 B.

3. **Both variants scale roughly linearly with `PipelineCount`.** Going from 0 to 100 pipelines, `PipelineOptimization` adds about 9.7 ns per pipeline, while `PipelineFactoryOptimization` adds about 13.7 ns per pipeline.

4. **Allocations grow faster for `PipelineFactoryOptimization`.** The marginal cost is about 96 B per additional pipeline for `PipelineOptimization` and about 128 B for `PipelineFactoryOptimization`. At 100 pipelines this gives 9,832 B vs 13,024 B (1.32x). The allocation ratio plateaus at about 1.32x.

5. **Gen1 collections appear from 20 pipelines upward** for both variants (Gen1 column in the full reports), in line with the growing allocation volume.

6. **Results are stable across runs.** Run-to-run variation of the mean is typically within about 2-3%. The largest deviations are `PipelineOptimization` at 20 pipelines in the Second run (269.4 ns vs 260-263 ns in the others) and `PipelineFactoryOptimization` at 20 pipelines in the Second run (352.9 ns vs 343-347 ns).

## Full Reports

- [First](first-test/PipelineBehaviors-report-github.md)
- [Second](second-test/PipelineBehaviors-report-github.md)
- [Third](third-test/PipelineBehaviors-report-github.md)
- [Fourth](fourth-test/PipelineBehaviors-report-github.md)
