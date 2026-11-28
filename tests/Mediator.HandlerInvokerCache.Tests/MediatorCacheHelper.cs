using System.Collections.Concurrent;
using System.Reflection;

namespace Mediator.HandlerInvokerCache.Tests;

public static class MediatorCacheHelper
{
    public static ConcurrentDictionary<Type, (Type RequestHandlerType, Delegate Invoker)> GetRequestHandlerCache(
        MediatorHandlerInvokerCache mediator)
    {
        var field = typeof(MediatorHandlerInvokerCache).GetField(
            "_cache",
            BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(field);
        
        var value = field!.GetValue(mediator);
        Assert.NotNull(value);
        
        return Assert.IsType<ConcurrentDictionary<Type, (Type RequestHandlerType, Delegate Invoker)>>(value);
    }
}