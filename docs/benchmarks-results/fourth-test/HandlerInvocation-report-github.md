```

BenchmarkDotNet v0.15.8, Linux CachyOS
AMD Ryzen AI 9 HX 370 w/ Radeon 890M, 1 CPU, 24 logical and 12 physical cores
.NET SDK 10.0.114
  [Host]     : .NET 10.0.14 (10.0.14, 42.42.42.42424), X64 RyuJIT x86-64-v4
  Job-HKVPMI : .NET 10.0.14 (10.0.14, 42.42.42.42424), X64 RyuJIT x86-64-v4

IterationCount=30  LaunchCount=5  WarmupCount=10  

```
| Method                  | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Rank | Gen0   | Allocated | Alloc Ratio |
|------------------------ |----------:|----------:|----------:|----------:|------:|--------:|-----:|-------:|----------:|------------:|
| DirectViaInterface      |  3.482 ns | 0.0384 ns | 0.1392 ns |  3.452 ns |  1.00 |    0.06 |    2 | 0.0086 |      72 B |        1.00 |
| Direct                  |  3.346 ns | 0.0232 ns | 0.0828 ns |  3.333 ns |  0.96 |    0.04 |    1 | 0.0086 |      72 B |        1.00 |
| Reflection              | 25.513 ns | 0.1332 ns | 0.4842 ns | 25.508 ns |  7.34 |    0.31 |    5 | 0.0162 |     136 B |        1.89 |
| InvokeWithExpression    |  5.917 ns | 0.0731 ns | 0.2619 ns |  5.849 ns |  1.70 |    0.10 |    3 | 0.0086 |      72 B |        1.00 |
| InvokeWithMethodInvoker | 12.103 ns | 0.0989 ns | 0.3557 ns | 12.059 ns |  3.48 |    0.17 |    4 | 0.0115 |      96 B |        1.33 |
