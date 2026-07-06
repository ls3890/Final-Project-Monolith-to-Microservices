# Phase 5 - Monitoring and Observability

## Scope
This phase adds structured centralized logging, health endpoints wired to compose healthchecks, and end-to-end traceability with CorrelationId.

## Task 5.1 - Structured Logging + Aggregation
Logging stack:
- Serilog in microservices + API gateway
- Seq as centralized log aggregator

Code wiring:
- ApiGateway/Program.cs
- OrderService/Program.cs
- InventoryService/Program.cs
- ProductCatalogService/Program.cs
- NotificationService/Program.cs

Package wiring:
- Serilog.AspNetCore
- Serilog.Sinks.Seq

Compose wiring:
- project-Chinese-sale/docker-compose.yml
  - seq service (datalust/seq)
  - SEQ_URL env var for core services

## Task 5.2 - /health + compose healthchecks
Implemented /health endpoints:
- OrderService/Program.cs
- InventoryService/Program.cs
- ProductCatalogService/Program.cs
- NotificationService/Program.cs
- ApiGateway/Program.cs

Compose healthchecks are wired in:
- project-Chinese-sale/docker-compose.yml

## Task 5.3 - Correlation ID traceability
CorrelationId is generated in OrderService and propagated in saga events.

Correlation fields exist in shared contracts:
- SharedContracts/OrderEvents.cs

Structured logs include CorrelationId in saga flow:
- OrderService/Controllers/OrdersController.cs
- OrderService/OrderSagaConsumer.cs
- InventoryService/Program.cs
- NotificationService/NotificationConsumer.cs

## Checkpoint Mapping
Given an order ID and correlation ID, the saga story can be traced across services in Seq.

## Run
```bash
docker compose -f docker-compose.yml up --build
```

## Seq UI
- http://localhost:5341
