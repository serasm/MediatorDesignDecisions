using Mediator.TypedEntry.Tests.Extensions;
using Mediator.TypedEntry.Tests.TestData;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.TypedEntry.Tests;

[Trait("Category", "Performance")]
public sealed class AllocationTests
{
    private static readonly Task<int> Done = Task.FromResult(42);

    [Fact]
    public void SendAsync_WithoutBehaviors_DoesNotAllocate_AfterWarmup()
    {
        using var provider = new ServiceCollection()
            .AddHandler<PingRequest>((_, _) => Done)
            .BuildServiceProvider();
        var mediator = new MediatorTypedEntry(provider, new RequestEntryCache(new RequestEntryFactory()));
        var request = new PingRequest(1);

        for (var i = 0; i < 1_000; i++)
            _ = mediator.SendAsync(request);

        const int iterations = 10_000;
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < iterations; i++)
            _ = mediator.SendAsync(request);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.True(allocated < iterations, $"Allocated {allocated} bytes over {iterations} calls.");
    }
}