# Phase 1 - Monolith Baseline

## Scope
This baseline uses one .NET 8 Web API and one relational database.

- API: backend monolith at project-Chinese-sale/Backend/project/projact/projact
- DB: SQL Server container (single database: ChineseSaleDb)
- Compose file: project-Chinese-sale/docker-compose.phase1.yml

## Architecture Diagram
```mermaid
flowchart LR
    Client[Web Client / Swagger] --> API[Monolith API (.NET 8)]
    API --> DB[(SQL Server: ChineseSaleDb)]

    subgraph API Layers
      C[Controllers]
      B[Business Services]
      D[DAL / EF Core]
    end

    API --> C --> B --> D --> DB
```

## Core Endpoints (Monolith)
- POST /api/Auth/register
- POST /api/Auth/login
- GET /api/Gifts
- POST /api/Gifts
- PUT /api/Gifts/{id}
- DELETE /api/Gifts/{id}
- POST /api/purchases
- GET /api/purchases/cart
- POST /api/purchases/confirm

## Expected Phase 1 Checkpoint Flow
1. Start stack with one command:
   - docker compose -f docker-compose.phase1.yml up --build
2. Login (get JWT):
   - POST /api/Auth/login
3. Create product (gift):
   - POST /api/Gifts
4. Place order:
   - POST /api/purchases
   - POST /api/purchases/confirm
5. Verify inventory behavior in monolith DB state (gift quantity/customer purchase counters via existing endpoints and DB records).

## 3 Scale Problems Expected in Monolith
1. Single deployment unit bottleneck
   - Any change requires redeploying the entire app, increasing release risk and slowing delivery.
2. Shared database contention
   - All modules compete on the same DB resources and schema, creating lock/contention hotspots under load.
3. Poor fault isolation
   - A failure in one domain path can degrade the whole API, reducing availability for unrelated features.

## Run / Stop
- Run:
  - docker compose -f docker-compose.phase1.yml up --build
- Stop:
  - docker compose -f docker-compose.phase1.yml down
