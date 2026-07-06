# Phase 2 - Split into Microservices

## Scope
This phase refactors the baseline monolith into independent services with database-per-service and polyglot persistence.

## Task 2.1 - Service Split
Implemented services:
- OrderService
- ProductCatalogService
- InventoryService
- NotificationService

Service folders:
- ../OrderService
- ../ProductCatalogService
- ../InventoryService
- ../NotificationService

## Task 2.2 - Database-per-Service
Current ownership model:
- OrderService -> SQL Server database: orders
- ProductCatalogService -> MongoDB database: productcatalog (document model)
- InventoryService -> PostgreSQL database: inventory
- NotificationService -> no business persistence DB (event consumer role); message broker is RabbitMQ

Operational wiring is defined in docker-compose:
- project-Chinese-sale/docker-compose.yml

## Task 2.3 - Polyglot Persistence (NoSQL)
Chosen families and rationale:
1. ProductCatalogService -> MongoDB (document)
   - Product shape can vary by category.
   - Document model handles flexible attributes without heavy schema migrations.
2. Redis (key-value) for ProductCatalogService cache-aside
   - Fast read path for repeated product lookups.
   - Low-latency key access for hot items.
3. OrderService remains relational (SQL Server)
   - Order flow is money-sensitive and requires ACID guarantees.

## Task 2.4 - ADRs
ADR files:
- docs/adr/ADR-001-order-sqlserver.md
- docs/adr/ADR-002-product-mongodb.md
- docs/adr/ADR-003-inventory-postgresql.md
- docs/adr/ADR-004-product-cache-redis.md

## Phase 2 Checkpoint (How to verify)
1. Run stack:
   - docker compose -f docker-compose.yml up --build
2. Verify all services are up:
   - orderservice, productcatalogservice, inventoryservice, notificationservice
3. Verify per-service persistence paths:
   - Order create/read works against SQL Server (orders DB)
   - Product create/read works against MongoDB
   - Inventory read/update works against PostgreSQL
4. Verify end-to-end order still possible (sync baseline path acceptable for this phase).

## Notes
- Shared infrastructure may use one engine instance (for example SQL Server), while each service still owns its own schema/database and access boundary.
- Later phases add gateway, saga, and observability on top of this foundation.
