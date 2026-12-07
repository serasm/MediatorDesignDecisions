# Closures

A closure appears when a lambda captures variables from an outer scope.

Example:
```csharp
int index = -1;

Task<TResponse> Next()
{
    index++;

    return ...
}
```

The compiler generates an object to store captured variables.

Captured variables:

- index
- pipelines
- request
- handler
- cancellation token

depending on the implementation.

ClosurePipeline relies on this mechanism to model pipeline execution.

## Common Misconception

Closures are often assumed to be expensive.

Benchmarks in this project showed that a closure-based pipeline implementation outperformed the alternative reentrant implementation.

This demonstrates that avoiding closures does not automatically lead to better performance.
