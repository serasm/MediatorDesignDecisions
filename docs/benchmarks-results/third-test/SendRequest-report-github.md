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
| **Basic**                       | **Singleton**       | **171.260 ns** | **1.7903 ns** | **5.8881 ns** | **169.692 ns** |  **1.00** |    **0.05** |    **5** | **0.0353** |     **296 B** |        **1.00** |
| HandlersCache               | Singleton       |  18.894 ns | 0.2249 ns | 0.7268 ns |  18.644 ns |  0.11 |    0.01 |    2 | 0.0115 |      96 B |        0.32 |
| PipelineOptimization        | Singleton       |  54.032 ns | 0.5236 ns | 1.6848 ns |  53.941 ns |  0.32 |    0.01 |    4 | 0.0172 |     144 B |        0.49 |
| PipelineFactoryOptimization | Singleton       |  52.810 ns | 0.3253 ns | 1.0421 ns |  52.669 ns |  0.31 |    0.01 |    4 | 0.0172 |     144 B |        0.49 |
| DirectViaInterface          | Singleton       |   3.318 ns | 0.0273 ns | 0.0902 ns |   3.312 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.24 |
| ScopeOnly                   | Singleton       |  41.243 ns | 0.4284 ns | 1.4149 ns |  40.836 ns |  0.24 |    0.01 |    3 | 0.0325 |     272 B |        0.92 |
|                             |                 |            |           |           |            |       |         |      |        |           |             |
| **Basic**                       | **Scoped**          | **182.208 ns** | **2.1466 ns** | **6.9384 ns** | **181.027 ns** |  **1.00** |    **0.05** |    **5** | **0.0353** |     **296 B** |        **1.00** |
| HandlersCache               | Scoped          |  32.572 ns | 0.4482 ns | 1.4228 ns |  31.924 ns |  0.18 |    0.01 |    2 | 0.0114 |      96 B |        0.32 |
| PipelineOptimization        | Scoped          |  65.088 ns | 0.3867 ns | 1.2554 ns |  64.962 ns |  0.36 |    0.01 |    3 | 0.0172 |     144 B |        0.49 |
| PipelineFactoryOptimization | Scoped          |  65.846 ns | 0.3195 ns | 1.0328 ns |  65.930 ns |  0.36 |    0.01 |    3 | 0.0172 |     144 B |        0.49 |
| DirectViaInterface          | Scoped          |   3.428 ns | 0.0311 ns | 0.1024 ns |   3.407 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.24 |
| ScopeOnly                   | Scoped          |  75.791 ns | 3.0232 ns | 9.9006 ns |  69.598 ns |  0.42 |    0.06 |    4 | 0.0573 |     480 B |        1.62 |
|                             |                 |            |           |           |            |       |         |      |        |           |             |
| **Basic**                       | **Transient**       | **163.540 ns** | **2.2601 ns** | **7.3053 ns** | **160.019 ns** |  **1.00** |    **0.06** |    **5** | **0.0381** |     **320 B** |        **1.00** |
| HandlersCache               | Transient       |  20.296 ns | 0.1278 ns | 0.4186 ns |  20.263 ns |  0.12 |    0.01 |    2 | 0.0143 |     120 B |        0.38 |
| PipelineOptimization        | Transient       |  55.488 ns | 0.5921 ns | 1.9557 ns |  55.149 ns |  0.34 |    0.02 |    4 | 0.0200 |     168 B |        0.53 |
| PipelineFactoryOptimization | Transient       |  54.157 ns | 0.3001 ns | 0.9829 ns |  53.940 ns |  0.33 |    0.02 |    4 | 0.0200 |     168 B |        0.53 |
| DirectViaInterface          | Transient       |   3.660 ns | 0.0304 ns | 0.0990 ns |   3.639 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.23 |
| ScopeOnly                   | Transient       |  44.131 ns | 0.5083 ns | 1.6858 ns |  44.326 ns |  0.27 |    0.02 |    3 | 0.0353 |     296 B |        0.93 |
