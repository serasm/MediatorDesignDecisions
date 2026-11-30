```

BenchmarkDotNet v0.15.8, Linux CachyOS
AMD Ryzen AI 9 HX 370 w/ Radeon 890M, 1 CPU, 24 logical and 12 physical cores
.NET SDK 10.0.114
  [Host]     : .NET 10.0.14 (10.0.14, 42.42.42.42424), X64 RyuJIT x86-64-v4
  Job-RUCBQY : .NET 10.0.14 (10.0.14, 42.42.42.42424), X64 RyuJIT x86-64-v4

IterationCount=1  LaunchCount=15  RunStrategy=ColdStart  
WarmupCount=0  

```
| Method                      | Mean      | Error    | StdDev   | Ratio | RatioSD | Allocated | Alloc Ratio |
|---------------------------- |----------:|---------:|---------:|------:|--------:|----------:|------------:|
| Basic                       |  6.142 ms | 1.082 ms | 1.012 ms |  1.02 |    0.21 |    1152 B |        1.00 |
| HandlersCache               | 12.549 ms | 1.675 ms | 1.566 ms |  2.09 |    0.37 |     160 B |        0.14 |
| PipelineOptimization        | 15.639 ms | 2.861 ms | 2.676 ms |  2.60 |    0.55 |     232 B |        0.20 |
| PipelineFactoryOptimization | 15.244 ms | 1.196 ms | 1.119 ms |  2.53 |    0.38 |     232 B |        0.20 |
