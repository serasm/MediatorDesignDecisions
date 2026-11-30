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
| **Basic**                       | **Singleton**       | **163.466 ns** | **1.0670 ns** | **3.4336 ns** | **164.226 ns** |  **1.00** |    **0.03** |    **6** | **0.0353** |     **296 B** |        **1.00** |
| HandlersCache               | Singleton       |  18.621 ns | 0.2152 ns | 0.7049 ns |  18.278 ns |  0.11 |    0.00 |    2 | 0.0115 |      96 B |        0.32 |
| PipelineOptimization        | Singleton       |  54.108 ns | 0.9476 ns | 3.0493 ns |  52.787 ns |  0.33 |    0.02 |    4 | 0.0172 |     144 B |        0.49 |
| PipelineFactoryOptimization | Singleton       |  57.387 ns | 1.6780 ns | 5.3999 ns |  54.649 ns |  0.35 |    0.03 |    5 | 0.0172 |     144 B |        0.49 |
| DirectViaInterface          | Singleton       |   3.337 ns | 0.0230 ns | 0.0754 ns |   3.320 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.24 |
| ScopeOnly                   | Singleton       |  41.336 ns | 0.3391 ns | 1.1200 ns |  41.279 ns |  0.25 |    0.01 |    3 | 0.0325 |     272 B |        0.92 |
|                             |                 |            |           |           |            |       |         |      |        |           |             |
| **Basic**                       | **Scoped**          | **177.644 ns** | **2.1780 ns** | **7.0710 ns** | **179.320 ns** |  **1.00** |    **0.06** |    **5** | **0.0353** |     **296 B** |        **1.00** |
| HandlersCache               | Scoped          |  31.621 ns | 0.1571 ns | 0.4964 ns |  31.519 ns |  0.18 |    0.01 |    2 | 0.0114 |      96 B |        0.32 |
| PipelineOptimization        | Scoped          |  66.215 ns | 0.3437 ns | 1.1108 ns |  66.340 ns |  0.37 |    0.02 |    3 | 0.0172 |     144 B |        0.49 |
| PipelineFactoryOptimization | Scoped          |  66.543 ns | 0.5024 ns | 1.5801 ns |  66.729 ns |  0.38 |    0.02 |    3 | 0.0172 |     144 B |        0.49 |
| DirectViaInterface          | Scoped          |   3.393 ns | 0.0204 ns | 0.0668 ns |   3.384 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.24 |
| ScopeOnly                   | Scoped          |  69.846 ns | 0.4085 ns | 1.3145 ns |  69.922 ns |  0.39 |    0.02 |    4 | 0.0573 |     480 B |        1.62 |
|                             |                 |            |           |           |            |       |         |      |        |           |             |
| **Basic**                       | **Transient**       | **167.034 ns** | **1.5845 ns** | **5.0072 ns** | **167.323 ns** |  **1.00** |    **0.04** |    **5** | **0.0381** |     **320 B** |        **1.00** |
| HandlersCache               | Transient       |  20.545 ns | 0.1174 ns | 0.3845 ns |  20.590 ns |  0.12 |    0.00 |    2 | 0.0143 |     120 B |        0.38 |
| PipelineOptimization        | Transient       |  54.451 ns | 0.2840 ns | 0.9221 ns |  54.499 ns |  0.33 |    0.01 |    4 | 0.0200 |     168 B |        0.53 |
| PipelineFactoryOptimization | Transient       |  54.930 ns | 0.3875 ns | 1.2690 ns |  54.821 ns |  0.33 |    0.01 |    4 | 0.0200 |     168 B |        0.53 |
| DirectViaInterface          | Transient       |   3.604 ns | 0.0238 ns | 0.0762 ns |   3.600 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.23 |
| ScopeOnly                   | Transient       |  42.787 ns | 0.4081 ns | 1.3536 ns |  42.725 ns |  0.26 |    0.01 |    3 | 0.0353 |     296 B |        0.93 |
