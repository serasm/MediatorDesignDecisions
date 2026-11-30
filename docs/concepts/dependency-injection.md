# Dependency Injection

Dependency Injection (DI) is a design pattern where dependencies are provided by an external container instead of being created directly by a class.

## Why Use DI?

Without DI:

```csharp
var handler = new UserHandler();
```

With DI:

```csharp
var handler = serviceProvider.GetService(handlerType);
```

Benefits:

- Easier testing
- Lower coupling
- Centralized object creation
- Lifetime management

## Service Lifetimes

The benchmarks were executed using three different lifetimes.

### Singleton

One instance for the entire application.

Characteristics:

- Lowest creation cost
- Shared state
- Fastest benchmark results

### Scoped

One instance per scope.

Typically used in ASP.NET Core requests.

Characteristics:

- Additional scope management cost
- New instance per request

### Transient

New instance every resolution.

Characteristics:

- Highest object creation frequency
- Stateless services

## Project Usage

Handlers are resolved using:

```csharp
_serviceProvider.GetService(handlerType)
```

Pipeline behaviors are resolved using:

```csharp
serviceProvider.GetServices<
    IPipelineBehavior<TRequest, TResponse>>();
```

The benchmark suite intentionally measures the impact of different lifetimes on mediator performance.
