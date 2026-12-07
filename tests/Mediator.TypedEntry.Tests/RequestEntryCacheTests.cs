using System.Collections.Concurrent;
using Mediator.Core.Requests;
using Mediator.TypedEntry.Tests.TestData;

namespace Mediator.TypedEntry.Tests;

public sealed class RequestEntryCacheTests
{
    [Fact]
    public void Constructor_NullFactory_Throws()
        => Assert.Throws<ArgumentNullException>(() => new RequestEntryCache(null!));

    [Fact]
    public void GetOrAdd_SameRequestType_ReturnsSameEntry()
    {
        var cache = new RequestEntryCache(new RequestEntryFactory());

        Assert.Same(
            cache.GetOrAdd<int>(typeof(PingRequest)),
            cache.GetOrAdd<int>(typeof(PingRequest)));
    }

    [Fact]
    public void GetOrAdd_DifferentRequestTypes_ReturnDifferentEntries()
    {
        var cache = new RequestEntryCache(new RequestEntryFactory());

        Assert.NotSame(
            cache.GetOrAdd<int>(typeof(PingRequest)),
            cache.GetOrAdd<int>(typeof(OtherRequest)));
    }

    [Fact]
    public void GetOrAdd_AfterFirstCall_DoesNotCallTheFactoryAgain()
    {
        var factory = new CountingFactory(new RequestEntryFactory());
        var cache = new RequestEntryCache(factory);

        for (var i = 0; i < 100; i++)
            cache.GetOrAdd<int>(typeof(PingRequest));

        Assert.Equal(1, factory.Calls);
    }

    [Fact]
    public void GetOrAdd_Concurrent_AllCallersGetTheSameEntry()
    {
        var factory = new CountingFactory(new RequestEntryFactory());
        var cache = new RequestEntryCache(factory);
        var entries = new ConcurrentBag<object>();

        Parallel.For(0, 500, _ => entries.Add(cache.GetOrAdd<int>(typeof(PingRequest))));

        var first = entries.First();
        Assert.All(entries, e => Assert.Same(first, e));
        Assert.True(factory.Calls >= 1);
    }

    private sealed class CountingFactory : IRequestEntryFactory
    {
        private readonly IRequestEntryFactory _inner;
        private int _calls;

        public CountingFactory(IRequestEntryFactory inner) => _inner = inner;

        public int Calls => Volatile.Read(ref _calls);

        public RequestEntry<TResponse> Create<TResponse>(Type requestType)
        {
            Interlocked.Increment(ref _calls);
            return _inner.Create<TResponse>(requestType);
        }
    }
}