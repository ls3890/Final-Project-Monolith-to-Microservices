# Phase 3 - Gateway, BFF, and Load Balancing

## Scope
This phase routes client traffic through a gateway, adds a BFF aggregation endpoint, and prepares horizontal scaling proof for ProductCatalogService.

## Task 3.1 - API Gateway
Gateway technology: .NET API Gateway with Ocelot.

Relevant files:
- ApiGateway/Program.cs
- ApiGateway/ocelot.json
- project-Chinese-sale/docker-compose.yml (service: apigateway)

Behavior:
- Client enters through gateway on port 8080.
- Ocelot routes upstream paths to downstream services.

## Task 3.2 - BFF Endpoint
BFF endpoint:
- GET /api/bff/order-details/{orderId}

Aggregation:
- Order data from OrderService
- Product data from ProductCatalogService
- Inventory data from InventoryService

Relevant files:
- OrderService/Program.cs (BFF endpoint implementation)
- ApiGateway/ocelot.json (upstream route /api/bff/*)

## Task 3.3 - Load Balancing (ProductCatalogService)
Prepared for scaling:
- productcatalogservice has no fixed container_name in compose
- Product responses include header X-Container-Id

Relevant file:
- ProductCatalogService/Controllers/ProductsController.cs

To run replicas:
```bash
docker compose -f docker-compose.yml up --build --scale productcatalogservice=2
```

## Checkpoint Criteria Mapping
- Client talks through gateway:
  - use http://localhost:8080/*
- BFF exists and aggregates 2+ services:
  - /api/bff/order-details/{id}
- Catalog service supports 2+ replicas and can be validated by X-Container-Id changes.

## Notes
- Existing monolith route /api/* is still available through gateway for legacy frontend compatibility.
- Next phases keep this boundary and add async saga + observability.
