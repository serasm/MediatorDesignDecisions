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
| DirectViaInterface      |  3.499 ns | 0.0314 ns | 0.1145 ns |  1.00 |    0.05 |    2 | 0.0086 |      72 B |        1.00 |
| Direct                  |  3.288 ns | 0.0181 ns | 0.0662 ns |  0.94 |    0.04 |    1 | 0.0086 |      72 B |        1.00 |
| Reflection              | 25.174 ns | 0.1201 ns | 0.4349 ns |  7.20 |    0.26 |    5 | 0.0162 |     136 B |        1.89 |
| InvokeWithExpression    |  5.753 ns | 0.0633 ns | 0.2276 ns |  1.65 |    0.08 |    3 | 0.0086 |      72 B |        1.00 |
| InvokeWithMethodInvoker | 11.979 ns | 0.0620 ns | 0.2198 ns |  3.43 |    0.13 |    4 | 0.0115 |      96 B |        1.33 |
