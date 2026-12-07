# SendAsync Execution Flow

## Baseline

Request
→ Build IRequestHandler type
→ Resolve handler
→ Find HandleAsync
→ Invoke via reflection

## HandlerInvokerCache

Request
→ Lookup cached delegate
→ Resolve handler
→ Execute delegate

## ClosurePipeline

Request
→ Resolve cached handler delegate
→ Resolve pipeline chain
→ Execute pipeline behaviors
→ Execute handler

## ReentrantPipeline

Request
→ Resolve cached handler delegate
→ Resolve pipeline chain
→ Execute reentrant continuation chain
→ Execute handler

## TypedEntry
Request 
→ Lookup RequestEntry 
→ Resolve typed handler 
→ Resolve behaviors (if any) 
→ Execute SharedIndexPipelineRunner 
→ Execute handler