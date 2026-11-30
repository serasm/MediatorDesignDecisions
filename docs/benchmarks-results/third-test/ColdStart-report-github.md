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
| Basic                       |  5.417 ms | 0.4284 ms | 0.4007 ms |  1.00 |    0.09 |    1152 B |        1.00 |
| HandlersCache               | 11.016 ms | 0.8254 ms | 0.7721 ms |  2.04 |    0.19 |     160 B |        0.14 |
| PipelineOptimization        | 14.626 ms | 0.7019 ms | 0.6566 ms |  2.71 |    0.20 |     232 B |        0.20 |
| PipelineFactoryOptimization | 15.271 ms | 2.4681 ms | 2.3087 ms |  2.83 |    0.45 |     232 B |        0.20 |
