```

BenchmarkDotNet v0.15.8, Linux CachyOS
AMD Ryzen AI 9 HX 370 w/ Radeon 890M, 1 CPU, 24 logical and 12 physical cores
.NET SDK 10.0.114
  [Host]     : .NET 10.0.14 (10.0.14, 42.42.42.42424), X64 RyuJIT x86-64-v4
  Job-RUCBQY : .NET 10.0.14 (10.0.14, 42.42.42.42424), X64 RyuJIT x86-64-v4

IterationCount=1  LaunchCount=15  RunStrategy=ColdStart  
WarmupCount=0  

```
| Method                      | Mean      | Error     | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|---------------------------- |----------:|----------:|----------:|------:|--------:|----------:|------------:|
| Basic                       |  5.749 ms | 1.4994 ms | 1.4026 ms |  1.03 |    0.28 |    1152 B |        1.00 |
| HandlersCache               | 11.429 ms | 0.8365 ms | 0.7825 ms |  2.05 |    0.31 |     160 B |        0.14 |
| PipelineOptimization        | 15.278 ms | 2.1091 ms | 1.9728 ms |  2.74 |    0.51 |     232 B |        0.20 |
| PipelineFactoryOptimization | 15.056 ms | 2.5772 ms | 2.4107 ms |  2.70 |    0.56 |     232 B |        0.20 |
