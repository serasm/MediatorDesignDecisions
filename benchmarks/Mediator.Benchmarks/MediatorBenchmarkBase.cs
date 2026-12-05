using Microsoft.Extensions.Configuration;

namespace Mediator.Benchmarks;

public abstract class MediatorBenchmarkBase
{
    protected string? LicenseKey { get; private set; }

    public virtual void GlobalSetup()
    {
        var config = new ConfigurationBuilder()
            .AddUserSecrets<MediatorBenchmarkBase>()
            .AddEnvironmentVariables()
            .Build();

        LicenseKey = config["MediatR:LicenseKey"];
    }
}