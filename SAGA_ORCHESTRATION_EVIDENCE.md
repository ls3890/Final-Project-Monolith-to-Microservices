# Saga Orchestration Evidence Checklist

## 1) Start stack
```bash
docker compose -f docker-compose.yml up --build
```

## 2) Trigger order creation
- Create order through API.
- Capture `X-Correlation-Id` response header.

## 3) Verify orchestration sequence in logs
Expected sequence (by same CorrelationId):
1. OrderService publishes `ReserveInventoryCommand` (queue: inventory-commands)
2. InventoryService consumes command and publishes result (`InventoryReserved` / `InventoryRejected`)
3. OrderService consumes inventory result, updates order status, publishes `OrderNotificationEvent` (queue: order-notifications)
4. NotificationService consumes final `order-notifications` message

Suggested commands:
```bash
docker compose -f docker-compose.yml logs -f orderservice
docker compose -f docker-compose.yml logs -f inventoryservice
docker compose -f docker-compose.yml logs -f notificationservice
```

## 4) Failure path evidence
- Submit out-of-stock order.
- Verify:
  - InventoryService emits rejected event
  - OrderService marks order cancelled
  - NotificationService logs final cancelled status from order-notifications queue

## 5) Screenshots
- Orchestration command log (`ReserveInventoryCommand`)
- Inventory result log
- Final orchestrated notification log
- Same CorrelationId visible in all three services

## 6) Stop
```bash
docker compose -f docker-compose.yml down
```
