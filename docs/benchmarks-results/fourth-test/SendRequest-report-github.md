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
| **Basic**                       | **Singleton**       | **166.177 ns** | **2.0331 ns** | **6.6007 ns** | **168.167 ns** |  **1.00** |    **0.06** |    **5** | **0.0353** |     **296 B** |        **1.00** |
| HandlersCache               | Singleton       |  18.447 ns | 0.1233 ns | 0.3932 ns |  18.328 ns |  0.11 |    0.01 |    2 | 0.0115 |      96 B |        0.32 |
| PipelineOptimization        | Singleton       |  53.521 ns | 0.4442 ns | 1.4421 ns |  52.983 ns |  0.32 |    0.02 |    4 | 0.0172 |     144 B |        0.49 |
| PipelineFactoryOptimization | Singleton       |  53.345 ns | 0.2961 ns | 0.9442 ns |  53.164 ns |  0.32 |    0.01 |    4 | 0.0172 |     144 B |        0.49 |
| DirectViaInterface          | Singleton       |   3.386 ns | 0.0320 ns | 0.1039 ns |   3.376 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.24 |
| ScopeOnly                   | Singleton       |  40.455 ns | 0.3742 ns | 1.2413 ns |  40.283 ns |  0.24 |    0.01 |    3 | 0.0325 |     272 B |        0.92 |
|                             |                 |            |           |           |            |       |         |      |        |           |             |
| **Basic**                       | **Scoped**          | **179.219 ns** | **1.6492 ns** | **5.3542 ns** | **178.397 ns** |  **1.00** |    **0.04** |    **5** | **0.0353** |     **296 B** |        **1.00** |
| HandlersCache               | Scoped          |  32.185 ns | 0.2035 ns | 0.6547 ns |  32.241 ns |  0.18 |    0.01 |    2 | 0.0114 |      96 B |        0.32 |
| PipelineOptimization        | Scoped          |  64.595 ns | 0.2729 ns | 0.8702 ns |  64.452 ns |  0.36 |    0.01 |    3 | 0.0172 |     144 B |        0.49 |
| PipelineFactoryOptimization | Scoped          |  65.601 ns | 0.4748 ns | 1.4796 ns |  65.696 ns |  0.37 |    0.01 |    3 | 0.0172 |     144 B |        0.49 |
| DirectViaInterface          | Scoped          |   3.471 ns | 0.0394 ns | 0.1290 ns |   3.445 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.24 |
| ScopeOnly                   | Scoped          |  69.515 ns | 0.5101 ns | 1.6850 ns |  69.399 ns |  0.39 |    0.01 |    4 | 0.0573 |     480 B |        1.62 |
|                             |                 |            |           |           |            |       |         |      |        |           |             |
| **Basic**                       | **Transient**       | **161.479 ns** | **1.0863 ns** | **3.5574 ns** | **161.774 ns** |  **1.00** |    **0.03** |    **5** | **0.0381** |     **320 B** |        **1.00** |
| HandlersCache               | Transient       |  21.217 ns | 0.1924 ns | 0.6300 ns |  21.223 ns |  0.13 |    0.00 |    2 | 0.0143 |     120 B |        0.38 |
| PipelineOptimization        | Transient       |  55.143 ns | 0.4203 ns | 1.3646 ns |  54.717 ns |  0.34 |    0.01 |    4 | 0.0200 |     168 B |        0.53 |
| PipelineFactoryOptimization | Transient       |  55.676 ns | 0.6285 ns | 2.0314 ns |  55.385 ns |  0.34 |    0.01 |    4 | 0.0200 |     168 B |        0.53 |
| DirectViaInterface          | Transient       |   3.592 ns | 0.0251 ns | 0.0819 ns |   3.588 ns |  0.02 |    0.00 |    1 | 0.0086 |      72 B |        0.23 |
| ScopeOnly                   | Transient       |  42.281 ns | 0.3493 ns | 1.1489 ns |  42.156 ns |  0.26 |    0.01 |    3 | 0.0353 |     296 B |        0.93 |
