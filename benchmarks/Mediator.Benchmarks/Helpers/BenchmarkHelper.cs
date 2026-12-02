using Microsoft.Extensions.DependencyInjection;

namespace Mediator.Benchmarks.Helpers;

internal static class BenchmarkHelper
{
    public static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();

        // Custom mediator

        services.AddSingleton<
            IRequestHandler<CustomRequest, int>,
            CustomRequestHandler>();

        services.AddSingleton<
            IPipelineBehavior<CustomRequest, int>,
            LoggingPipeline>();

        services.AddSingleton<
            IPipelineBehavior<CustomRequest, int>,
            ValidationPipeline>();

        // MediatR

        services.AddSingleton<
            MediatR.IRequestHandler<MediatrRequest, int>,
            MediatrRequestHandler>();

        services.AddSingleton<
            MediatR.IPipelineBehavior<MediatrRequest, int>,
            MediatrLoggingPipeline>();

        services.AddSingleton<
            MediatR.IPipelineBehavior<MediatrRequest, int>,
            MediatrValidationPipeline>();

        return services.BuildServiceProvider();
    }
}