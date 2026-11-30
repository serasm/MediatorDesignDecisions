# Future Ideas

Experiments that were considered but never implemented.

## MethodInfo.CreateDelegate

Potential alternative to Expression Trees.

Reason not implemented:

Expression Trees already achieved the desired performance characteristics.

---

## Source Generator

Generate handler invokers at compile time.

Potential benefit:

- Zero runtime compilation
- Better cold start

Potential cost:

- Increased complexity

---

## ValueTask Support

Potential reduction of allocations for synchronous completion paths.

Not investigated.

---

## FrozenDictionary

Potential cache optimization.

Not investigated.

---

## NativeAOT Compatibility

Interesting future direction.

Expression compilation may require redesign.
