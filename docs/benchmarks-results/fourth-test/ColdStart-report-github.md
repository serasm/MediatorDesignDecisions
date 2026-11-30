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
| Basic                       |  5.746 ms | 0.9592 ms | 0.8972 ms |  1.02 |    0.19 |    1152 B |        1.00 |
| HandlersCache               | 11.380 ms | 1.1677 ms | 1.0923 ms |  2.01 |    0.29 |     160 B |        0.14 |
| PipelineOptimization        | 14.599 ms | 0.7943 ms | 0.7430 ms |  2.58 |    0.32 |     232 B |        0.20 |
| PipelineFactoryOptimization | 14.907 ms | 1.3822 ms | 1.2929 ms |  2.64 |    0.37 |     232 B |        0.20 |
