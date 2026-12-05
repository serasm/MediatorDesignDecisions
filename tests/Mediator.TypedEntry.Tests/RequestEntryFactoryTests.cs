using Mediator.TypedEntry.Tests.Extensions;
using Mediator.TypedEntry.Tests.TestData;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.TypedEntry.Tests;

public sealed class RequestEntryFactoryTests
{
    [Fact]
    public async Task Create_Default_ReturnsEntryThatHandlesRequests()
    {
        using var provider = new ServiceCollection()
            .AddHandler<PingRequest>((r, _) => Task.FromResult(r.Value + 1))
            .BuildServiceProvider();

        var entry = new RequestEntryFactory().Create<int>(typeof(PingRequest));

        Assert.Equal(2, await entry.SendAsync(provider, new PingRequest(1), CancellationToken.None));
    }

    [Fact]
    public void Constructor_NullExecutorDefinition_Throws()
        => Assert.Throws<ArgumentNullException>(() => new RequestEntryFactory(null!));

    [Theory]
    [InlineData(typeof(string))]
    [InlineData(typeof(List<>))]
    [InlineData(typeof(SharedIndexPipelineExecutor<PingRequest, int>))]
    public void Constructor_InvalidExecutorDefinition_Throws(Type executorDefinition)
        => Assert.Throws<ArgumentException>(() => new RequestEntryFactory(executorDefinition));

    [Fact]
    public void Create_ExecutorNotImplementingTheInterface_FailsOnFirstUse()
    {
        var factory = new RequestEntryFactory(typeof(Dictionary<,>));

        Assert.ThrowsAny<Exception>(() => factory.Create<int>(typeof(PingRequest)));
    }
}