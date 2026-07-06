# Phase 5 Evidence Checklist

## 1) Start stack
```bash
docker compose -f docker-compose.yml up --build
```

## 2) Verify health
- Check /health endpoints via gateway/service routes.
- Verify compose health status in `docker ps`.

## 3) Open log aggregator
- Seq UI: http://localhost:5341

## 4) Create one order flow
- Trigger one order (happy path or failure path).
- Note the `X-Correlation-Id` response header from order creation.

## 5) Trace by CorrelationId in Seq
- Search query in Seq:
  - CorrelationId = "<value>"
- Expected logs from:
  - OrderService (created, published, final status)
  - InventoryService (received, reserved/rejected, published)
  - NotificationService (final notification)

## 6) Required screenshots
- Seq dashboard open
- Filtered logs by one CorrelationId showing multi-service journey
- /health endpoint success
- docker containers healthy

## 7) Stop stack
```bash
docker compose -f docker-compose.yml down
```
