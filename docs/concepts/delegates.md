# Delegates

A delegate is a type-safe function pointer.

Project example:
```csharp
Func<
    object,
    IRequest<TResponse>,
    CancellationToken,
    Task<TResponse>>
```

The mediator stores compiled delegates in cache and reuses them for every request.

## Why Delegates Matter In This Project

The main optimization introduced by HandlerInvokerCache is based on converting:

Reflection

↓

Compiled Delegate

Once the delegate is compiled, invocation becomes a normal method call and no additional reflection is required.
