# Final Project - From Monolith to Production-Grade Microservices

This repository contains the final course project for evolving a working monolith into a distributed microservices system with production-style patterns.

The business domain is based on a Chinese Auction system, and the implementation includes an end-to-end e-commerce order flow required by the assignment:
- Browse products
- Place an order
- Reserve inventory
- Notify customer on confirmation/rejection

## Assignment Coverage

The project covers all mandatory parts of Phases 1-4 and includes a full observability phase as an extension.

- Phase 1 (Monolith baseline): completed
- Phase 2 (Microservices + database-per-service + polyglot): completed
- Phase 3 (Gateway + BFF + load balancing): completed
- Phase 4 (Async messaging + saga + cache): completed
- Phase 5 (Observability): implemented as additional value

Detailed Hebrew mapping file:
- [FINAL_PROJECT_REQUIREMENTS_MAPPING_HE.md](FINAL_PROJECT_REQUIREMENTS_MAPPING_HE.md)

## Architecture Summary

Core services:
- `OrderService`
- `ProductCatalogService`
- `InventoryService`
- `NotificationService`
- `ApiGateway`

Supporting infrastructure:
- SQL Server (orders + monolith baseline DB)
- MongoDB (catalog)
- PostgreSQL (inventory)
- Redis (cache-aside for catalog)
- RabbitMQ (main saga broker)
- Kafka (additional comparative stream)
- Elasticsearch (search)
- Neo4j (recommendations graph)
- Seq (centralized structured logging)

## Repository Structure

- `docker-compose.yml` - main microservices stack
- `docker-compose.phase1.yml` - phase 1 monolith baseline stack
- `docs/adr/` - ADR documents for data technology decisions
- `PHASE*_*.md` - phase writeups and evidence checklists

## Quick Start

Prerequisites:
- Docker Desktop
- Docker Compose v2

Run full microservices stack:

```bash
docker compose -f docker-compose.yml up --build
```

Main endpoints:
- API Gateway: `http://localhost:8080`
- Seq UI: `http://localhost:5341`
- Elasticsearch: `http://localhost:9200`
- Neo4j Browser: `http://localhost:7474`

Stop stack:

```bash
docker compose -f docker-compose.yml down
```

Run Phase 1 monolith baseline:

```bash
docker compose -f docker-compose.phase1.yml up --build
```

## Phase-by-Phase Documentation

### Phase 1 - Monolith Baseline
- [PHASE1_MONOLITH.md](PHASE1_MONOLITH.md)
- [PHASE1_EVIDENCE.md](PHASE1_EVIDENCE.md)

### Phase 2 - Microservices + Polyglot Persistence
- [PHASE2_MICROSERVICES.md](PHASE2_MICROSERVICES.md)
- [docs/adr/ADR-001-order-sqlserver.md](docs/adr/ADR-001-order-sqlserver.md)
- [docs/adr/ADR-002-product-mongodb.md](docs/adr/ADR-002-product-mongodb.md)
- [docs/adr/ADR-003-inventory-postgresql.md](docs/adr/ADR-003-inventory-postgresql.md)
- [docs/adr/ADR-004-product-cache-redis.md](docs/adr/ADR-004-product-cache-redis.md)

### Phase 3 - Gateway, BFF, Load Balancing
- [PHASE3_GATEWAY_BFF_LB.md](PHASE3_GATEWAY_BFF_LB.md)
- [PHASE3_EVIDENCE.md](PHASE3_EVIDENCE.md)

### Phase 4 - Async Messaging, Saga, Cache
- [PHASE4_ASYNC_SAGA_CACHE.md](PHASE4_ASYNC_SAGA_CACHE.md)
- [PHASE4_EVIDENCE.md](PHASE4_EVIDENCE.md)
- [SAGA_ORCHESTRATION_VS_CHOREOGRAPHY.md](SAGA_ORCHESTRATION_VS_CHOREOGRAPHY.md)
- [SAGA_ORCHESTRATION_EVIDENCE.md](SAGA_ORCHESTRATION_EVIDENCE.md)
- [KAFKA_RABBITMQ_COMPARISON.md](KAFKA_RABBITMQ_COMPARISON.md)
- [KAFKA_FLOW_EVIDENCE.md](KAFKA_FLOW_EVIDENCE.md)

### Phase 5 - Observability (Extension)
- [PHASE5_OBSERVABILITY.md](PHASE5_OBSERVABILITY.md)
- [PHASE5_EVIDENCE.md](PHASE5_EVIDENCE.md)

### Additional Polyglot Evidence
- [ELASTICSEARCH_SEARCH.md](ELASTICSEARCH_SEARCH.md)
- [ELASTICSEARCH_EVIDENCE.md](ELASTICSEARCH_EVIDENCE.md)
- [NEO4J_RECOMMENDATIONS.md](NEO4J_RECOMMENDATIONS.md)
- [NEO4J_EVIDENCE.md](NEO4J_EVIDENCE.md)

## Notes for Reviewers

- Client traffic is routed through the gateway (`ApiGateway`).
- BFF endpoint is available at `/api/bff/order-details/{orderId}`.
- Product service supports horizontal scaling; proof uses `X-Container-Id` response header.
- Saga supports both happy path and compensation path (out-of-stock rejection).
- Structured logs with `CorrelationId` can be traced across services in Seq.

## License

Academic submission for educational use.
