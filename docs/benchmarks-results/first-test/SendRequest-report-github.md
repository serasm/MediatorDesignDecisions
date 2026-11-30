```

BenchmarkDotNet v0.15.8, Linux CachyOS
AMD Ryzen AI 9 HX 370 w/ Radeon 890M, 1 CPU, 24 logical and 12 physical cores
.NET SDK 10.0.114
  [Host]     : .NET 10.0.14 (10.0.14, 42.42.42.42424), X64 RyuJIT x86-64-v4
  Job-BKTQSU : .NET 10.0.14 (10.0.14, 42.42.42.42424), X64 RyuJIT x86-64-v4

IterationCount=25  LaunchCount=5  WarmupCount=8  

```
| Method                      | HandlerLifetime | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Rank | Gen0   | Allocated | Alloc Ratio |
|---------------------------- |---------------- |-----------:|----------:|----------:|-----------:|------:|--------:|-----:|-------:|----------:|------------:|
| **Basic**                       | **Singleton**       | **168.829 ns** | **1.0359 ns** | **3.3631 ns** | **168.350 ns** |  **1.00** |    **0.03** |    **5** | **0.0353** |     **296 B** |        **1.00** |
| HandlersCache               | Singleton       |  18.310 ns | 0.1120 ns | 0.3652 ns |  18.334 ns |  0.11 |    0.00 |    2 | 0.0115 |      96 B |        0.32 |
| PipelineOptimization        | Singleton       |  52.749 ns | 0.2789 ns | 0.9095 ns |  52.566 ns |  0.31 |    0.01 |    4 | 0.0172 |     144 B |        0.49 |
| PipelineFactoryOptimization | Singleton       |  53.482 ns | 0.4263 ns | 1.3900 ns |  53.143 ns |  0.32 |    0.01 |    4 | 0.0172 |     144 B |        0.49 |
| DirectViaInterface          | Singleton       |   3.330 ns | 0.0220 ns | 0.0705 ns |   3.318 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.24 |
| ScopeOnly                   | Singleton       |  40.691 ns | 0.2911 ns | 0.9576 ns |  40.548 ns |  0.24 |    0.01 |    3 | 0.0325 |     272 B |        0.92 |
|                             |                 |            |           |           |            |       |         |      |        |           |             |
| **Basic**                       | **Scoped**          | **181.652 ns** | **1.1128 ns** | **3.6286 ns** | **182.219 ns** |  **1.00** |    **0.03** |    **5** | **0.0353** |     **296 B** |        **1.00** |
| HandlersCache               | Scoped          |  32.349 ns | 0.3426 ns | 1.1123 ns |  32.044 ns |  0.18 |    0.01 |    2 | 0.0114 |      96 B |        0.32 |
| PipelineOptimization        | Scoped          |  67.138 ns | 0.7685 ns | 2.4398 ns |  66.980 ns |  0.37 |    0.02 |    3 | 0.0172 |     144 B |        0.49 |
| PipelineFactoryOptimization | Scoped          |  66.194 ns | 0.5179 ns | 1.6741 ns |  65.363 ns |  0.36 |    0.01 |    3 | 0.0172 |     144 B |        0.49 |
| DirectViaInterface          | Scoped          |   3.423 ns | 0.0286 ns | 0.0940 ns |   3.431 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.24 |
| ScopeOnly                   | Scoped          |  69.346 ns | 0.3673 ns | 1.1818 ns |  69.294 ns |  0.38 |    0.01 |    4 | 0.0573 |     480 B |        1.62 |
|                             |                 |            |           |           |            |       |         |      |        |           |             |
| **Basic**                       | **Transient**       | **164.854 ns** | **1.5104 ns** | **4.9249 ns** | **164.483 ns** |  **1.00** |    **0.04** |    **5** | **0.0381** |     **320 B** |        **1.00** |
| HandlersCache               | Transient       |  20.942 ns | 0.3264 ns | 1.0734 ns |  20.639 ns |  0.13 |    0.01 |    2 | 0.0143 |     120 B |        0.38 |
| PipelineOptimization        | Transient       |  55.876 ns | 0.6175 ns | 2.0137 ns |  55.521 ns |  0.34 |    0.02 |    4 | 0.0200 |     168 B |        0.53 |
| PipelineFactoryOptimization | Transient       |  54.165 ns | 0.2271 ns | 0.7499 ns |  54.140 ns |  0.33 |    0.01 |    4 | 0.0200 |     168 B |        0.53 |
| DirectViaInterface          | Transient       |   3.617 ns | 0.0354 ns | 0.1154 ns |   3.612 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.23 |
| ScopeOnly                   | Transient       |  44.058 ns | 0.3986 ns | 1.3222 ns |  44.136 ns |  0.27 |    0.01 |    3 | 0.0353 |     296 B |        0.93 |
