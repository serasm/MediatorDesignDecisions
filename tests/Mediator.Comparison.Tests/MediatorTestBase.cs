using Mediator.Core;
using Mediator.Core.Requests;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.Comparison.Tests;

public abstract class MediatorTestBase : IDisposable
{
    private readonly List<IDisposable> _disposables = new();

    protected abstract IMediator CreateMediator(IServiceProvider provider);

    protected IMediator Build(IServiceCollection services, bool scoped = false)
    {
        var root = services.BuildServiceProvider();
        _disposables.Add(root);

        IServiceProvider provider = root;
        if (scoped)
        {
            var scope = root.CreateScope();
            _disposables.Add(scope);
            provider = scope.ServiceProvider;
        }

        return CreateMediator(provider);
    }

    protected static Task<int> Send(IMediator mediator, IRequest<int> request, CancellationToken ct = default)
        => mediator.SendAsync(request, ct);

    public void Dispose()
    {
        foreach (var disposable in _disposables)
            disposable.Dispose();
    }
}