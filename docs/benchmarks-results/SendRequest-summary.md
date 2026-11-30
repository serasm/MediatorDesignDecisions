# SendRequest Benchmark Summary

Results of the `SendRequest` benchmark aggregated over four independent runs (First, Second, Third, Fourth). Full per-run reports are linked at the bottom.

## Environment

| Item | Value |
|------|-------|
| BenchmarkDotNet | v0.15.8 |
| OS | Linux CachyOS |
| CPU | AMD Ryzen AI 9 HX 370 w/ Radeon 890M (12 physical / 24 logical cores) |
| Runtime | .NET 10.0.14, X64 RyuJIT x86-64-v4 |
| SDK | .NET SDK 10.0.114 |
| Job settings | `IterationCount=25`, `LaunchCount=5`, `WarmupCount=8` |
| Baseline | `Basic` (per `HandlerLifetime`) |

All four runs used the same hardware, runtime and job configuration, so the numbers are directly comparable.

## Results

`Mean` values are in nanoseconds. `Avg` is the arithmetic mean of the four run means. `Ratio` is `Avg` divided by the `Basic` `Avg` for the same lifetime. `Allocated` was identical in all runs.

### HandlerLifetime = Singleton

| Method | First | Second | Third | Fourth | Avg | Ratio | Allocated |
|--------|------:|-------:|------:|-------:|----:|------:|----------:|
| Basic | 168.83 | 163.47 | 171.26 | 166.18 | **167.43** | 1.00 | 296 B |
| HandlersCache | 18.31 | 18.62 | 18.89 | 18.45 | **18.57** | 0.11 | 96 B |
| PipelineOptimization | 52.75 | 54.11 | 54.03 | 53.52 | **53.60** | 0.32 | 144 B |
| PipelineFactoryOptimization | 53.48 | 57.39 | 52.81 | 53.35 | **54.26** | 0.32 | 144 B |
| DirectViaInterface | 3.33 | 3.34 | 3.32 | 3.39 | **3.34** | 0.02 | 72 B |
| ScopeOnly | 40.69 | 41.34 | 41.24 | 40.46 | **40.93** | 0.24 | 272 B |

### HandlerLifetime = Scoped

| Method | First | Second | Third | Fourth | Avg | Ratio | Allocated |
|--------|------:|-------:|------:|-------:|----:|------:|----------:|
| Basic | 181.65 | 177.64 | 182.21 | 179.22 | **180.18** | 1.00 | 296 B |
| HandlersCache | 32.35 | 31.62 | 32.57 | 32.19 | **32.18** | 0.18 | 96 B |
| PipelineOptimization | 67.14 | 66.22 | 65.09 | 64.60 | **65.76** | 0.36 | 144 B |
| PipelineFactoryOptimization | 66.19 | 66.54 | 65.85 | 65.60 | **66.05** | 0.37 | 144 B |
| DirectViaInterface | 3.42 | 3.39 | 3.43 | 3.47 | **3.43** | 0.02 | 72 B |
| ScopeOnly | 69.35 | 69.85 | 75.79 * | 69.52 | **71.13** | 0.39 | 480 B |

\* The Third run `ScopeOnly` result is a noisy outlier (StdDev 9.9 ns, median 69.6 ns). Excluding it, the average is about 69.6 ns.

### HandlerLifetime = Transient

| Method | First | Second | Third | Fourth | Avg | Ratio | Allocated |
|--------|------:|-------:|------:|-------:|----:|------:|----------:|
| Basic | 164.85 | 167.03 | 163.54 | 161.48 | **164.23** | 1.00 | 320 B |
| HandlersCache | 20.94 | 20.55 | 20.30 | 21.22 | **20.75** | 0.13 | 120 B |
| PipelineOptimization | 55.88 | 54.45 | 55.49 | 55.14 | **55.24** | 0.34 | 168 B |
| PipelineFactoryOptimization | 54.17 | 54.93 | 54.16 | 55.68 | **54.73** | 0.33 | 168 B |
| DirectViaInterface | 3.62 | 3.60 | 3.66 | 3.59 | **3.62** | 0.02 | 72 B |
| ScopeOnly | 44.06 | 42.79 | 44.13 | 42.28 | **43.31** | 0.26 | 296 B |

## Key Findings

1. **Every optimization beats `Basic`.** Speedups over `Basic` (based on `Avg`):

   | Method | Singleton | Scoped | Transient |
   |--------|----------:|-------:|----------:|
   | HandlersCache | 9.0x | 5.6x | 7.9x |
   | PipelineOptimization | 3.1x | 2.7x | 3.0x |
   | PipelineFactoryOptimization | 3.1x | 2.7x | 3.0x |
   | ScopeOnly | 4.1x | 2.5x | 3.8x |
   | DirectViaInterface | 50.1x | 52.5x | 45.4x |

2. **`HandlersCache` is the fastest of the optimized variants** in every lifetime (about 19-32 ns) and consistently holds Rank 2 in all runs. It also cuts allocations the most: 96 B vs 296 B (Singleton/Scoped) and 120 B vs 320 B (Transient).

3. **`PipelineOptimization` and `PipelineFactoryOptimization` are statistically indistinguishable.** The difference between them is below 1.5 ns on average in every lifetime, which is within run-to-run noise. Both allocate 144 B (168 B for Transient).

4. **`DirectViaInterface` is the floor**: about 3.3-3.6 ns and 72 B regardless of lifetime. It serves as the lower bound for what any variant can achieve.

5. **`ScopeOnly` in the Scoped lifetime is the exception on allocations**: 480 B, which is 1.62x more than `Basic` (296 B), even though it is faster in time. In the Singleton and Transient lifetimes it allocates 272 B and 296 B respectively (0.92x and 0.93x of `Basic`).

6. **Scoped is the most expensive lifetime** for every method except `DirectViaInterface`, while Singleton is the cheapest.

7. **Results are stable across runs.** Run-to-run variation of the mean is typically within about 5%. The exceptions are the `ScopeOnly`/Scoped outlier in the Third run and `PipelineFactoryOptimization`/Singleton in the Second run (57.4 ns, StdDev 5.4 ns vs about 53 ns in the other runs).

## Full Reports

- [First](first-test/SendRequest-report-github.md)
- [Second](second-test/SendRequest-report-github.md)
- [Third](third-test/SendRequest-report-github.md)
- [Fourth](fourth-test/SendRequest-report-github.md)
