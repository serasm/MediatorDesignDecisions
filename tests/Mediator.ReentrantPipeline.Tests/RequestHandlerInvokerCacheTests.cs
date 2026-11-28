using Mediator.ReentrantPipeline.Tests.TestData;

namespace Mediator.ReentrantPipeline.Tests;

public class RequestHandlerInvokerCacheTests
{
    [Fact]
    public void GetOrAdd_WhenCalledTwiceForSameRequestType_ReturnsCachedInvoker()
    {
        // Arrange
        var cache = new RequestHandlerInvokerCache();

        var firstInvoker = CreateInvoker();
        var secondInvoker = CreateInvoker();

        // Act
        var firstResult = cache.GetOrAdd<int>(
            typeof(FirstTestRequest),
            _ => (typeof(FirstTestRequestHandler), firstInvoker));

        var secondResult = cache.GetOrAdd<int>(
            typeof(FirstTestRequest),
            _ => (typeof(FirstTestRequestHandler), secondInvoker));

        // Assert
        Assert.Same(firstInvoker, firstResult.Invoker);
        Assert.Same(firstResult.Invoker, secondResult.Invoker);
        Assert.Equal(typeof(FirstTestRequestHandler), secondResult.RequestHandlerType);
    }

    [Fact]
    public void GetOrAdd_WhenCalledForDifferentRequestTypes_CreatesSeparateEntries()
    {
        // Arrange
        var cache = new RequestHandlerInvokerCache();

        var firstInvoker = CreateInvoker();
        var secondInvoker = CreateInvoker();

        // Act
        var firstResult = cache.GetOrAdd<int>(
            typeof(FirstTestRequest),
            _ => (typeof(FirstTestRequestHandler), firstInvoker));

        var secondResult = cache.GetOrAdd<string>(
            typeof(SecondTestRequest),
            _ => (typeof(SecondTestRequestHandler), secondInvoker));

        // Assert
        Assert.Same(firstInvoker, firstResult.Invoker);
        Assert.Same(secondInvoker, secondResult.Invoker);

        Assert.NotSame(firstResult.Invoker, secondResult.Invoker);
        Assert.Equal(typeof(FirstTestRequestHandler), firstResult.RequestHandlerType);
        Assert.Equal(typeof(SecondTestRequestHandler), secondResult.RequestHandlerType);
    }

    [Fact]
    public void GetOrAdd_WhenCalledConcurrently_ReturnsTheSameCachedInvoker()
    {
        // Arrange
        var cache = new RequestHandlerInvokerCache();
        var invokers = new Delegate[32];
        var factoryCallCount = 0;

        // Act
        Parallel.For(0, invokers.Length, index =>
        {
            var result = cache.GetOrAdd<int>(
                typeof(FirstTestRequest),
                _ =>
                {
                    Interlocked.Increment(ref factoryCallCount);

                    return (typeof(FirstTestRequestHandler), CreateInvoker());
                });

            invokers[index] = result.Invoker;
        });

        // Assert
        Assert.All(
            invokers,
            invoker => Assert.Same(invokers[0], invoker));

        Assert.InRange(factoryCallCount, 1, invokers.Length);
    }

    private static Delegate CreateInvoker()
    {
        var result = 42;

        return new Func<object, object, CancellationToken, Task<int>>(
            (_, _, _) => Task.FromResult(result));
    }
    
    [Fact]
    public void GetOrAdd_WhenCalledForSameRequestTypeAndDifferentResponseTypes_CreatesSeparateEntries()
    {
        // Arrange
        var cache = new RequestHandlerInvokerCache();

        var intInvoker = CreateInvoker();
        var stringInvoker = new Func<object, object, CancellationToken, Task<string>>(
            (_, _, _) => Task.FromResult("42"));

        // Act
        var intResult = cache.GetOrAdd<int>(
            typeof(FirstTestRequest),
            _ => (typeof(FirstTestRequestHandler), intInvoker));

        var stringResult = cache.GetOrAdd<string>(
            typeof(FirstTestRequest),
            _ => (typeof(FirstTestRequestHandler), stringInvoker));

        // Assert
        Assert.Same(intInvoker, intResult.Invoker);
        Assert.Same(stringInvoker, stringResult.Invoker);
        Assert.NotSame(intResult.Invoker, stringResult.Invoker);
    }
}