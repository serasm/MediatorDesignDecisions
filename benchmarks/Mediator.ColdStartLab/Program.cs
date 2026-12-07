using System.Diagnostics;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using Mediator.Core.Pipelines;
using Mediator.Core.Requests;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.ColdStartLab;

internal static class Program
{
    private sealed record Options(int Runs, int Discard, int Behaviors, string? Isolate, bool Child);

    private static int Main(string[] args)
    {
        var options = Parse(args);
        return options.Child ? RunChild(options) : RunParent(options);
    }

    private static Options Parse(string[] args)
    {
        int runs = 30, discard = 3, behaviors = 0;
        string? isolate = null;
        var child = false;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--runs": runs = int.Parse(args[++i], CultureInfo.InvariantCulture); break;
                case "--discard": discard = int.Parse(args[++i], CultureInfo.InvariantCulture); break;
                case "--behaviors": behaviors = int.Parse(args[++i], CultureInfo.InvariantCulture); break;
                case "--isolate": isolate = args[++i]; break;
                case "--child": child = true; break;
                default: throw new ArgumentException($"Unknown argument: {args[i]}");
            }
        }

        return new Options(runs, discard, behaviors, isolate, child);
    }

    private static int RunParent(Options options)
    {
        Console.WriteLine($"Runtime: {RuntimeInformation.FrameworkDescription}, {RuntimeInformation.OSDescription}");
        Console.WriteLine($"Mode: {(options.Isolate is null ? "full path" : "isolate " + options.Isolate)}, behaviors={options.Behaviors}, " +
                          $"runs={options.Runs} (+{options.Discard} discarded)");
        foreach (var variable in new[] { "DOTNET_TieredPGO", "DOTNET_TieredCompilation", "DOTNET_TC_QuickJitForLoops", "DOTNET_ReadyToRun" })
        {
            var value = Environment.GetEnvironmentVariable(variable);
            if (value is not null)
                Console.WriteLine($"  {variable}={value}");
        }
        Console.WriteLine();

        var keys = new List<string>();
        var samples = new Dictionary<string, List<double>>();

        for (var run = 0; run < options.Discard + options.Runs; run++)
        {
            var info = ChildStartInfo(options);
            using var process = Process.Start(info)!;
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                Console.Error.WriteLine($"Child failed with exit code {process.ExitCode}:\n{output}");
                return 1;
            }

            if (run < options.Discard)
                continue;

            var line = output.Split('\n').FirstOrDefault(l => l.StartsWith("RESULT ", StringComparison.Ordinal));
            if (line is null)
            {
                Console.Error.WriteLine($"Child printed no RESULT line:\n{output}");
                return 1;
            }

            foreach (var pair in line["RESULT ".Length..].Trim().Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = pair.Split('=');
                var value = double.Parse(parts[1], CultureInfo.InvariantCulture);

                if (!samples.TryGetValue(parts[0], out var list))
                {
                    samples[parts[0]] = list = new List<double>();
                    keys.Add(parts[0]);
                }
                list.Add(value);
            }
        }

        PrintTable(keys, samples);
        return 0;
    }

    private static ProcessStartInfo ChildStartInfo(Options options)
    {
        var executable = Environment.ProcessPath!;
        var info = new ProcessStartInfo
        {
            FileName = executable,
            RedirectStandardOutput = true,
            UseShellExecute = false
        };

        if (Path.GetFileNameWithoutExtension(executable).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
            info.ArgumentList.Add(Assembly.GetEntryAssembly()!.Location);

        info.ArgumentList.Add("--child");
        info.ArgumentList.Add("--behaviors");
        info.ArgumentList.Add(options.Behaviors.ToString(CultureInfo.InvariantCulture));
        if (options.Isolate is not null)
        {
            info.ArgumentList.Add("--isolate");
            info.ArgumentList.Add(options.Isolate);
        }

        return info;
    }

    private static void PrintTable(List<string> keys, Dictionary<string, List<double>> samples)
    {
        var totalMedian = samples.TryGetValue("total", out var totals) ? Median(totals) : 0;

        Console.WriteLine($"{"phase",-22}{"median",10}{"mean",10}{"stddev",10}{"min",10}{"max",10}{"% total",9}");
        Console.WriteLine(new string('-', 81));

        foreach (var key in keys)
        {
            var values = samples[key];
            var median = Median(values);
            var mean = values.Average();
            var stdDev = Math.Sqrt(values.Sum(v => (v - mean) * (v - mean)) / Math.Max(1, values.Count - 1));
            var share = totalMedian > 0 && key != "recorderNs" ? $"{median / totalMedian * 100:F1}%" : "";

            Console.WriteLine(
                $"{key,-22}{F(median),10}{F(mean),10}{F(stdDev),10}{F(values.Min()),10}{F(values.Max()),10}{share,9}");
        }

        Console.WriteLine();
        Console.WriteLine("All values in microseconds (recorderNs in nanoseconds per measured scope).");
        if (samples.ContainsKey("total"))
        {
            Console.WriteLine("cacheMiss = dictionary overhead of the invoker cache (inclusive time minus the factory work).");
            Console.WriteLine("pipelineCacheMiss = the same for the pipeline cache. unaccounted = total minus all measured phases");
            Console.WriteLine("(async state machine, casts, anything not instrumented).");
        }
    }

    private static string F(double value) => value.ToString("F1", CultureInfo.InvariantCulture);

    private static double Median(List<double> values)
    {
        var sorted = values.OrderBy(v => v).ToList();
        var mid = sorted.Count / 2;
        return sorted.Count % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2;
    }

    private static int RunChild(Options options)
    {
        return options.Isolate switch
        {
            null => ChildFullPath(options),
            "reflection" => ChildReflection(),
            "expr" => ChildExpression(),
            "delegate" => ChildCreateDelegate(),
            "getservices" => ChildGetServices(options),
            "resolvehandler" => ChildResolveHandler(options),
            _ => throw new ArgumentException($"Unknown isolation mode: {options.Isolate}")
        };
    }

    private static ServiceProvider BuildProvider(int behaviors)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IRequestHandler<LabRequest, int>, LabHandler>();
        for (var i = 0; i < behaviors; i++)
            services.AddTransient<IPipelineBehavior<LabRequest, int>, LabBehavior>();
        return services.BuildServiceProvider();
    }

    private static double Us(long ticks) => PhaseRecorder.ToMicroseconds(ticks);

    private static void Emit(params (string Key, double Value)[] items)
        => Console.WriteLine("RESULT " + string.Join(';', items.Select(i =>
            $"{i.Key}={i.Value.ToString("F3", CultureInfo.InvariantCulture)}")));

    private static int ChildFullPath(Options options)
    {
        using var provider = BuildProvider(options.Behaviors);
        var mediator = new InstrumentedMediator(provider, new InstrumentedInvokerCache(), new InstrumentedPipelineFactory());
        var request = new LabRequest(1);

        var overheadNs = PhaseRecorder.WarmUpAndMeasureOverheadNs();

        var start = Stopwatch.GetTimestamp();
        var result = mediator.SendAsync(request).GetAwaiter().GetResult();
        var total = Stopwatch.GetTimestamp() - start;

        if (result != 1)
            return 2;

        double P(Phase phase) => Us(PhaseRecorder.Get(phase));

        var invokerCache = P(Phase.InvokerCacheGetOrAdd);
        var reflection = P(Phase.Reflection);
        var exprBuild = P(Phase.ExprBuild);
        var exprCompile = P(Phase.ExprCompile);
        var resolveHandler = P(Phase.ResolveHandler);
        var pipelineCache = P(Phase.PipelineCacheGetOrAdd);
        var buildPipeline = P(Phase.BuildPipeline);
        var resolveBehaviors = P(Phase.ResolveBehaviors);
        var firstInvoke = P(Phase.FirstInvoke);

        var totalUs = Us(total);
        var accounted = invokerCache + resolveHandler + pipelineCache + resolveBehaviors + firstInvoke;

        Emit(
            ("total", totalUs),
            ("cacheMiss", invokerCache - reflection - exprBuild - exprCompile),
            ("reflection", reflection),
            ("exprBuild", exprBuild),
            ("exprCompile", exprCompile),
            ("resolveHandler", resolveHandler),
            ("pipelineCacheMiss", pipelineCache - buildPipeline),
            ("buildPipeline", buildPipeline),
            ("resolveBehaviors", resolveBehaviors),
            ("firstInvoke", firstInvoke),
            ("unaccounted", totalUs - accounted),
            ("recorderNs", overheadNs));
        return 0;
    }

    private static int ChildReflection()
    {
        PhaseRecorder.WarmUpAndMeasureOverheadNs();

        var start = Stopwatch.GetTimestamp();
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(typeof(LabRequest), typeof(int));
        var method = handlerType.GetMethod("HandleAsync");
        var elapsed = Stopwatch.GetTimestamp() - start;

        if (method is null)
            return 2;

        Emit(("reflection", Us(elapsed)));
        return 0;
    }

    private static int ChildExpression()
    {
        var handler = new LabHandler();
        var handlerType = typeof(IRequestHandler<LabRequest, int>);
        var handleMethod = handlerType.GetMethod("HandleAsync")!;
        var request = new LabRequest(1);

        PhaseRecorder.WarmUpAndMeasureOverheadNs();

        var t0 = Stopwatch.GetTimestamp();
        var handlerParam = Expression.Parameter(typeof(object), "handler");
        var requestParam = Expression.Parameter(typeof(IRequest<int>), "request");
        var ctParam = Expression.Parameter(typeof(CancellationToken), "cancellationToken");
        var body = Expression.Call(
            Expression.Convert(handlerParam, handlerType),
            handleMethod,
            Expression.Convert(requestParam, typeof(LabRequest)),
            ctParam);
        var lambda = Expression.Lambda<Func<object, IRequest<int>, CancellationToken, Task<int>>>(
            body, handlerParam, requestParam, ctParam);
        var t1 = Stopwatch.GetTimestamp();

        var compiled = lambda.Compile();
        var t2 = Stopwatch.GetTimestamp();

        var result = compiled(handler, request, CancellationToken.None).GetAwaiter().GetResult();
        var t3 = Stopwatch.GetTimestamp();

        if (result != 1)
            return 2;

        Emit(("exprBuild", Us(t1 - t0)), ("exprCompile", Us(t2 - t1)), ("firstInvoke", Us(t3 - t2)));
        return 0;
    }

    private static Task<TResponse> InvokeHandler<TRequest, TResponse>(
        object handler, IRequest<TResponse> request, CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
        => ((IRequestHandler<TRequest, TResponse>)handler).HandleAsync((TRequest)request, cancellationToken);

    private static int ChildCreateDelegate()
    {
        var handler = new LabHandler();
        var request = new LabRequest(1);
        var open = typeof(Program).GetMethod(nameof(InvokeHandler), BindingFlags.Static | BindingFlags.NonPublic)!;

        PhaseRecorder.WarmUpAndMeasureOverheadNs();

        var t0 = Stopwatch.GetTimestamp();
        var invoker = open
            .MakeGenericMethod(typeof(LabRequest), typeof(int))
            .CreateDelegate<Func<object, IRequest<int>, CancellationToken, Task<int>>>();
        var t1 = Stopwatch.GetTimestamp();

        var result = invoker(handler, request, CancellationToken.None).GetAwaiter().GetResult();
        var t2 = Stopwatch.GetTimestamp();

        if (result != 1)
            return 2;

        Emit(("createDelegate", Us(t1 - t0)), ("firstInvoke", Us(t2 - t1)));
        return 0;
    }

    private static int ChildGetServices(Options options)
    {
        using var provider = BuildProvider(options.Behaviors);

        PhaseRecorder.WarmUpAndMeasureOverheadNs();

        var t0 = Stopwatch.GetTimestamp();
        var first = provider.GetServices<IPipelineBehavior<LabRequest, int>>().ToArray();
        var t1 = Stopwatch.GetTimestamp();
        var second = provider.GetServices<IPipelineBehavior<LabRequest, int>>().ToArray();
        var t2 = Stopwatch.GetTimestamp();

        if (first.Length != options.Behaviors || second.Length != options.Behaviors)
            return 2;

        Emit(("firstGetServices", Us(t1 - t0)), ("secondGetServices", Us(t2 - t1)));
        return 0;
    }

    private static int ChildResolveHandler(Options options)
    {
        using var provider = BuildProvider(options.Behaviors);
        var handlerType = typeof(IRequestHandler<LabRequest, int>);

        PhaseRecorder.WarmUpAndMeasureOverheadNs();

        var t0 = Stopwatch.GetTimestamp();
        var first = provider.GetService(handlerType);
        var t1 = Stopwatch.GetTimestamp();
        var second = provider.GetService(handlerType);
        var t2 = Stopwatch.GetTimestamp();

        if (first is null || second is null)
            return 2;

        Emit(("firstResolve", Us(t1 - t0)), ("secondResolve", Us(t2 - t1)));
        return 0;
    }
}