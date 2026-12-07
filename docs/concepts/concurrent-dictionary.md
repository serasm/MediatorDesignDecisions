# ConcurrentDictionary

ConcurrentDictionary<TKey, TValue> is a thread-safe collection designed for concurrent reads and writes.

## Problem

A standard Dictionary<TKey, TValue> is not safe when multiple threads perform writes simultaneously.

Example:

```csharp
Dictionary<TKey, TValue>
```

Potential issues:

- Race conditions
- Exceptions
- Corrupted internal state

## Solution

```csharp
ConcurrentDictionary<TKey, TValue>
```

Provides:

- Thread-safe reads
- Thread-safe writes
- Lock-free reads in many scenarios
- Internal synchronization

## Project Usage

### RequestHandlerInvokerCache

Stores compiled handler delegates.

```csharp
ConcurrentDictionary<
    (Type RequestType, Type ResponseType),
    (Type RequestHandlerType, Delegate Invoker)>
```

Purpose:

- Avoid rebuilding expression trees
- Avoid recompiling delegates

### PipelineFactory

Stores compiled pipeline invokers.

```csharp
ConcurrentDictionary<
    (Type RequestType, Type ResponseType),
    Delegate>
```

Purpose:

- Build pipeline execution chain once
- Reuse for all future requests

### RequestEntryCache
Stores strongly typed request entries.

```csharp
ConcurrentDictionary<Type, object>
```

Purpose:
- Create request entries once
- Reuse dispatch strategy for all future requests

## Why Not Dictionary?

Multiple requests can execute simultaneously.

Without synchronization, duplicate entry creation and race conditions could occur.

ConcurrentDictionary allows the cache to be shared safely between all requests.
