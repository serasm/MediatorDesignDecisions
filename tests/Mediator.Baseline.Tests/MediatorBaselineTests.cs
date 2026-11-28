using Mediator.Baseline.Tests.TestData;
using Mediator.Core.Requests;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.Baseline.Tests;

public class MediatorBaselineTests
{
    [Fact]
    public void Constructor_ShouldThrow_WhenServiceProviderIsNull()
    {
        // Act
        var act = () => new MediatorBaseline(null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public async Task SendAsync_ShouldReturnHandlerResponse()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddTransient<
            IRequestHandler<FirstTestRequest, string>,
            FirstTestRequestHandler>();

        var serviceProvider = services.BuildServiceProvider();
        var mediator = new MediatorBaseline(serviceProvider);

        var request = new FirstTestRequest();

        // Act
        var result = await mediator.SendAsync(request);

        // Assert
        Assert.Equal("Hello", result);
    }

    [Fact]
    public async Task SendAsync_ShouldPassRequestToHandler()
    {
        // Arrange
        var handler = new CapturingFirstTestRequestHandler();

        var services = new ServiceCollection();

        services.AddSingleton<
            IRequestHandler<FirstTestRequest, string>>(handler);

        var serviceProvider = services.BuildServiceProvider();
        var mediator = new MediatorBaseline(serviceProvider);

        var request = new FirstTestRequest
        {
            Value = 42
        };

        // Act
        await mediator.SendAsync(request);

        // Assert
        Assert.Same(request, handler.ReceivedRequest);
    }

    [Fact]
    public async Task SendAsync_ShouldPassCancellationTokenToHandler()
    {
        // Arrange
        var handler = new CapturingFirstTestRequestHandler();

        var services = new ServiceCollection();

        services.AddSingleton<
            IRequestHandler<FirstTestRequest, string>>(handler);

        var serviceProvider = services.BuildServiceProvider();
        var mediator = new MediatorBaseline(serviceProvider);

        using var cancellationTokenSource = new CancellationTokenSource();

        // Act
        await mediator.SendAsync(
            new FirstTestRequest(),
            cancellationTokenSource.Token);

        // Assert
        Assert.Equal(
            cancellationTokenSource.Token,
            handler.ReceivedCancellationToken);
    }

    [Fact]
    public async Task SendAsync_ShouldThrow_WhenHandlerIsNotRegistered()
    {
        // Arrange
        var services = new ServiceCollection();

        var serviceProvider = services.BuildServiceProvider();
        var mediator = new MediatorBaseline(serviceProvider);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => mediator.SendAsync(new FirstTestRequest()));

        // Assert
        Assert.Equal(
            "No handler registered for type IRequestHandler`2",
            exception.Message);
    }

    [Fact]
    public async Task SendAsync_ShouldPropagateHandlerException()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddTransient<
            IRequestHandler<FirstTestRequest, string>,
            ThrowingFirstTestRequestHandler>();

        var serviceProvider = services.BuildServiceProvider();
        var mediator = new MediatorBaseline(serviceProvider);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => mediator.SendAsync(new FirstTestRequest()));

        // Assert
        Assert.Equal("Handler failed.", exception.Message);
    }

    [Fact]
    public async Task SendAsync_ShouldResolveCorrectHandlerForRequestType()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddTransient<
            IRequestHandler<FirstTestRequest, string>,
            FirstTestRequestHandler>();

        services.AddTransient<
            IRequestHandler<SecondTestRequest, string>,
            SecondTestRequestHandler>();

        var serviceProvider = services.BuildServiceProvider();
        var mediator = new MediatorBaseline(serviceProvider);

        // Act
        var firstResult = await mediator.SendAsync(
            new FirstTestRequest());

        var secondResult = await mediator.SendAsync(
            new SecondTestRequest());

        // Assert
        Assert.Equal("Hello", firstResult);
        Assert.Equal("World", secondResult);
    }
}