```

BenchmarkDotNet v0.15.8, Linux CachyOS
AMD Ryzen AI 9 HX 370 w/ Radeon 890M, 1 CPU, 24 logical and 12 physical cores
.NET SDK 10.0.114
  [Host]     : .NET 10.0.14 (10.0.14, 42.42.42.42424), X64 RyuJIT x86-64-v4
  Job-HKVPMI : .NET 10.0.14 (10.0.14, 42.42.42.42424), X64 RyuJIT x86-64-v4

IterationCount=30  LaunchCount=5  WarmupCount=10  

```
| Method                  | Mean      | Error     | StdDev    | Ratio | RatioSD | Rank | Gen0   | Allocated | Alloc Ratio |
|------------------------ |----------:|----------:|----------:|------:|--------:|-----:|-------:|----------:|------------:|
| DirectViaInterface      |  3.499 ns | 0.0466 ns | 0.1683 ns |  1.00 |    0.07 |    2 | 0.0086 |      72 B |        1.00 |
| Direct                  |  3.295 ns | 0.0327 ns | 0.1168 ns |  0.94 |    0.06 |    1 | 0.0086 |      72 B |        1.00 |
| Reflection              | 25.156 ns | 0.1231 ns | 0.4460 ns |  7.21 |    0.36 |    5 | 0.0162 |     136 B |        1.89 |
| InvokeWithExpression    |  5.789 ns | 0.0664 ns | 0.2406 ns |  1.66 |    0.10 |    3 | 0.0086 |      72 B |        1.00 |
| InvokeWithMethodInvoker | 11.903 ns | 0.0537 ns | 0.1939 ns |  3.41 |    0.17 |    4 | 0.0115 |      96 B |        1.33 |
