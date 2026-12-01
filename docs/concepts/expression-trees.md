# Expression Trees

Expression trees represent executable code as data.

Project example:
```
Expression.Call(...)
Expression.Lambda(...)
Compile()
```

The project uses expression trees to generate strongly typed handler delegates.

Reflection:
```
MethodInfo.Invoke(...)
```
↓

Compiled Delegate:
```
handler => handler.HandleAsync(...)
```
This shifts cost from every execution to a one-time compilation step.

## Why Expression Trees?

Alternatives considered:

- Reflection
- MethodInfo.CreateDelegate
- Expression Trees

Expression Trees were chosen because they allow generating strongly-typed delegates while still supporting runtime type discovery.

In this project the generated delegate is cached once and reused throughout the lifetime of the application.
