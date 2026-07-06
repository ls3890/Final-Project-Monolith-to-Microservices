# Saga Orchestration vs Choreography - Project Comparison

## What was changed
Original flow was choreography-oriented (services reacting directly to shared events).
Now a centralized orchestration step is added where OrderService acts as orchestrator.

Implemented additions:
- New command event: `ReserveInventoryCommand`
- Orchestrator publishes reserve command to `inventory-commands`
- InventoryService consumes command and publishes result (`InventoryReserved` / `InventoryRejected`)
- OrderService consumes result, updates order state, then publishes final `OrderNotificationEvent`
- NotificationService consumes final orchestrated status from `order-notifications`

Relevant files:
- SharedContracts/OrderEvents.cs
- OrderService/Controllers/OrdersController.cs
- OrderService/OrderSagaConsumer.cs
- InventoryService/Program.cs
- NotificationService/NotificationConsumer.cs

## Choreography model (before)
- Trigger event: `OrderPlaced`
- Each service decides next action based on events.
- Control flow is distributed and emergent.

### Pros
- Loose coupling
- No single central coordinator bottleneck

### Cons
- Harder to reason about global flow
- Harder to enforce one deterministic process owner
- Debugging branching behavior may be more complex

## Orchestration model (now)
- Central coordinator: OrderService
- Explicit command: `ReserveInventoryCommand`
- Explicit final state emission: `OrderNotificationEvent`

### Pros
- Clear single owner of process transitions
- Easier to implement explicit state machine logic
- Easier operational tracing of process lifecycle

### Cons
- Coordinator service becomes critical component
- Potential bottleneck if orchestration logic grows heavily

## Practical recommendation
- Use choreography for simple, decoupled domain reactions.
- Use orchestration when you need strict flow control, explicit compensation policies, and clearer operational governance.

In this project, both models are demonstrated:
- Choreography primitives still exist (`OrderPlaced` stream).
- Orchestrated reserve/decision path is now explicitly implemented.
