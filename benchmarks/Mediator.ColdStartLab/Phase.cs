using System.Diagnostics;

namespace Mediator.ColdStartLab;

public enum Phase
{
    InvokerCacheGetOrAdd,   // inclusive: dictionary lookup + factory (Reflection + ExprBuild + ExprCompile)
    Reflection,             // MakeGenericType + GetMethod, inside the invoker factory
    ExprBuild,              // building the expression tree
    ExprCompile,            // LambdaExpression.Compile()
    ResolveHandler,         // IServiceProvider.GetService(handlerType)
    PipelineCacheGetOrAdd,  // inclusive: dictionary lookup + BuildPipeline
    BuildPipeline,          // MakeGenericMethod(...).Invoke(...) inside the pipeline factory
    ResolveBehaviors,       // GetServices<IPipelineBehavior<,>>() + ToArray()
    FirstInvoke,            // handlerInvoker(...) (or RunPipeline): DynamicMethod JIT + handler JIT
    Count
}

public static class PhaseRecorder
{
    private static readonly long[] Ticks = new long[(int)Phase.Count];

    public static void Reset() => Array.Clear(Ticks);

    public static void Add(Phase phase, long ticks) => Ticks[(int)phase] += ticks;

    public static long Get(Phase phase) => Ticks[(int)phase];

    public static PhaseScope Measure(Phase phase) => new(phase);

    public static double ToMicroseconds(long ticks) => ticks * 1_000_000.0 / Stopwatch.Frequency;

    public static double WarmUpAndMeasureOverheadNs()
    {
        for (var i = 0; i < 2_000; i++)
        {
            using (Measure(Phase.Reflection)) { }
        }

        const int iterations = 100_000;
        var start = Stopwatch.GetTimestamp();
        for (var i = 0; i < iterations; i++)
        {
            using (Measure(Phase.Reflection)) { }
        }
        var elapsed = Stopwatch.GetTimestamp() - start;

        Reset();
        return elapsed * 1_000_000_000.0 / Stopwatch.Frequency / iterations;
    }
}

public readonly struct PhaseScope : IDisposable
{
    private readonly Phase _phase;
    private readonly long _start;

    public PhaseScope(Phase phase)
    {
        _phase = phase;
        _start = Stopwatch.GetTimestamp();
    }

    public void Dispose() => PhaseRecorder.Add(_phase, Stopwatch.GetTimestamp() - _start);
}
