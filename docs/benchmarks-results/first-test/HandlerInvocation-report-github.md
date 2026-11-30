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
| DirectViaInterface      |  3.543 ns | 0.0400 ns | 0.1433 ns |  3.516 ns |  1.00 |    0.06 |    2 | 0.0086 |      72 B |        1.00 |
| Direct                  |  3.335 ns | 0.0282 ns | 0.1003 ns |  3.332 ns |  0.94 |    0.05 |    1 | 0.0086 |      72 B |        1.00 |
| Reflection              | 28.174 ns | 1.2648 ns | 4.6144 ns | 25.900 ns |  7.96 |    1.34 |    5 | 0.0162 |     136 B |        1.89 |
| InvokeWithExpression    |  5.734 ns | 0.0575 ns | 0.2083 ns |  5.733 ns |  1.62 |    0.09 |    3 | 0.0086 |      72 B |        1.00 |
| InvokeWithMethodInvoker | 12.577 ns | 0.2590 ns | 0.9349 ns | 12.011 ns |  3.56 |    0.30 |    4 | 0.0115 |      96 B |        1.33 |
