# Reflection

Reflection allows inspecting and invoking members at runtime.

Project example:

```csharp
var handleMethod = handlerType.GetMethod("HandleAsync");

var result = handleMethod.Invoke(
    handler,
    parameters);
```

Advantages:

- Maximum flexibility
- No code generation

Disadvantages:

- Metadata lookup
- Runtime checks
- Additional allocations
- Higher invocation cost

## Why Reflection Was Used First

The initial goal was not performance.

The goal was correctness.

Reflection allowed building a working mediator implementation with minimal code and without introducing caching, code generation or additional abstractions.

Only after establishing a working baseline were optimizations introduced.
