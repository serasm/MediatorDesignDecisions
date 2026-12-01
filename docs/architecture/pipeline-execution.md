# Pipeline Execution

Both ClosurePipeline and ReentrantPipeline solve the same problem:

Given N pipeline behaviors:

P1
P2
P3
Handler

Execute them in order and allow each behavior to invoke the next step.

Result:
```mermaid
flowchart LP
 P1["P1"] --> P2["P2"]
 P2 --> P3["P3"]
 P3 --> H["Handler"]
```

The difference is how "next" is represented.
