# Phase 4 Evidence Checklist

## 1) Start stack
```bash
docker compose -f docker-compose.yml up --build
```

## 2) Happy path (in-stock)
1. Create/read a product in catalog and ensure inventory contains stock for ProductId.
2. Create an order via OrderService endpoint.
3. Observe logs:
   - OrderService: Published OrderPlaced
   - InventoryService: Stock reserved + Published InventoryReserved
   - OrderService: Order confirmed
   - NotificationService: Order confirmed notification log

Suggested log commands:
```bash
docker compose -f docker-compose.yml logs -f orderservice
docker compose -f docker-compose.yml logs -f inventoryservice
docker compose -f docker-compose.yml logs -f notificationservice
```

## 3) Failure path (out-of-stock)
1. Submit order with ProductId that has zero/no stock.
2. Observe logs:
   - InventoryService: Stock rejected (Reason=Out of stock)
   - OrderService: Order cancelled
   - NotificationService: cancelled notification log

Capture screenshot with CorrelationId visible in at least two services.

## 4) Cache-aside proof (Redis)
1. Call product by id first time:
   - expect Cache MISS then Cache SET
2. Call same product by id again:
   - expect Cache HIT
3. Update or delete product:
   - expect Cache INVALIDATE

Suggested command:
```bash
docker compose -f docker-compose.yml logs -f productcatalogservice
```

## 5) Evidence artifacts to submit
- Happy path logs screenshot
- Failure path logs screenshot
- Cache MISS/HIT screenshot
- Cache invalidation screenshot

## 6) Stop stack
```bash
docker compose -f docker-compose.yml down
```
