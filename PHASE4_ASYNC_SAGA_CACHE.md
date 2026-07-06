# Phase 4 - Async Messaging, Saga, and Caching

## Scope
This phase replaces synchronous order handling with broker-driven choreography and adds distributed cache-aside for product reads.

## Task 4.1 - Async Messaging
Technology: RabbitMQ.

Relevant wiring:
- Producer: OrderService publishes OrderPlaced
  - OrderService/Controllers/OrdersController.cs
- Consumer/Publisher: InventoryService consumes OrderPlaced, publishes inventory outcome
  - InventoryService/Program.cs (InventorySagaConsumer)
- Notification consumer:
  - NotificationService/NotificationConsumer.cs

Broker infrastructure:
- project-Chinese-sale/docker-compose.yml (service: rabbitmq)

## Task 4.2 - Order Saga (Choreography)
Implemented event flow:
1. OrderService creates order and publishes OrderPlaced
2. InventoryService evaluates stock:
   - publishes InventoryReserved or InventoryRejected
3. OrderService consumes inventory outcome and updates order status:
   - Confirmed on reserve
   - Cancelled on reject (compensation path)
4. NotificationService logs final state notifications

Shared event contracts:
- SharedContracts/OrderEvents.cs

## Task 4.3 - Failure Path Demonstration
Failure path is supported by design:
- Out-of-stock in InventoryService emits InventoryRejected.
- OrderService marks order as Cancelled.
- Logs include CorrelationId and reason.

Evidence steps are in PHASE4_EVIDENCE.md.

## Task 4.4 - Redis Cache-Aside
Cache layer:
- ProductCatalogService/Data/ProductRepository.cs

Behavior:
- Read by ID:
  - try Redis first
  - fallback to MongoDB
  - set Redis on miss
- Write operations:
  - update/delete invalidate cache key
  - update/create refresh cache key

Evidence logging:
- Cache HIT / MISS / SET / INVALIDATE logs are emitted explicitly.

## Checkpoint Mapping
- Happy path through broker: implemented
- Compensation path through broker: implemented
- Repeated catalog reads hit cache: implemented and logged

## Run
```bash
docker compose -f docker-compose.yml up --build
```
