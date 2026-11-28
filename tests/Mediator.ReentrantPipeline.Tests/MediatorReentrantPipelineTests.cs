using Mediator.Core.Requests;
using Mediator.ReentrantPipeline.Tests.Helpers;
using Mediator.ReentrantPipeline.Tests.TestData;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.ReentrantPipeline.Tests;

public class MediatorReentrantPipelineTests
{
    [Fact]
    public void Constructor_WhenServiceProviderIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new MediatorReentrantPipeline(
                null!,
                new RequestHandlerInvokerCache(),
                new PipelineFactory()));
    }

    [Fact]
    public void Constructor_WhenRequestHandlerInvokerCacheIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new MediatorReentrantPipeline(
                new ServiceCollection().BuildServiceProvider(),
                null!,
                new PipelineFactory()));
    }

    [Fact]
    public void Constructor_WhenPipelineFactoryIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new MediatorReentrantPipeline(
                new ServiceCollection().BuildServiceProvider(),
                new RequestHandlerInvokerCache(),
                null!));
    }

    [Fact]
    public async Task SendAsync_WhenHandlerIsRegistered_ReturnsExpectedResponse()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddTransient<
            IRequestHandler<FirstTestRequest, int>,
            FirstTestRequestHandler>();

        using var serviceProvider = services.BuildServiceProvider();

        var mediator = MediatorReentrantPipelineHelpers.CreateMediator(serviceProvider);
        var request = new FirstTestRequest(21);

        // Act
        var result = await mediator.SendAsync(request);

        // Assert
        Assert.Equal(42, result);
    }

    [Fact]
    public async Task SendAsync_WhenHandlerIsNotRegistered_ThrowsInvalidOperationException()
    {
        // Arrange
        using var serviceProvider =
            new ServiceCollection().BuildServiceProvider();

        var mediator = MediatorReentrantPipelineHelpers.CreateMediator(serviceProvider);

        var request = new FirstTestRequest(21);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => mediator.SendAsync(request));

        // Assert
        Assert.Contains(
            "No handler registered",
            exception.Message);
    }

    [Fact]
    public async Task SendAsync_WhenCalled_PassesCancellationTokenToHandler()
    {
        // Arrange
        var handler = new FirstTestRequestHandler();

        var services = new ServiceCollection();

        services.AddSingleton<
            IRequestHandler<FirstTestRequest, int>>(handler);

        using var serviceProvider = services.BuildServiceProvider();

        var mediator = MediatorReentrantPipelineHelpers.CreateMediator(serviceProvider);

        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        // Act
        await mediator.SendAsync(
            new FirstTestRequest(21),
            cancellationToken);

        // Assert
        Assert.Equal(cancellationToken, handler.ReceivedCancellationToken);
    }

    [Fact]
    public async Task SendAsync_WhenCalledForDifferentRequestTypes_UsesCorrectHandlers()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddTransient<
            IRequestHandler<FirstTestRequest, int>,
            FirstTestRequestHandler>();

        services.AddTransient<
            IRequestHandler<SecondTestRequest, string>,
            SecondTestRequestHandler>();

        using var serviceProvider = services.BuildServiceProvider();

        var mediator = MediatorReentrantPipelineHelpers.CreateMediator(serviceProvider);

        var firstRequest = new FirstTestRequest(21);
        var secondRequest = new SecondTestRequest("Hello");

        // Act
        var firstResult = await mediator.SendAsync(firstRequest);
        var secondResult = await mediator.SendAsync(secondRequest);

        // Assert
        Assert.Equal(42, firstResult);
        Assert.Equal("Hello World", secondResult);
    }
}