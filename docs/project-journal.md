# Project Journal

## Motivation

Understand reflection internals.

Understand expression trees.

Understand caching strategies.

Understand mediator implementations.

---

## Iteration 1

Reflection only.

Expectation:
Simple baseline.

Result:
Works but slow.

---

## Iteration 2

Compiled expression delegates.

Expectation:
Avoid runtime reflection.

Result:
Major improvement.

---

## Iteration 3

ClosurePipeline.

Expectation:
Support MediatR-like behaviors.

Result:
Good balance between flexibility and performance.

---

## Iteration 4

ReentrantPipeline.

Expectation:
Potentially faster execution.

Result:
Hypothesis disproven.

ClosurePipeline consistently won benchmark comparisons.
