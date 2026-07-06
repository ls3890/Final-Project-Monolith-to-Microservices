# Neo4j Recommendations (Customers Also Bought)

## Goal
Add a graph-based recommendation engine using Neo4j to support:
- write-side graph enrichment on confirmed orders
- read-side product recommendations endpoint

## Architecture
- On confirmed order (orchestrated saga success), `OrderService` writes:
  - `(Customer {id})-[:BOUGHT {count}]->(Product {id})`
- On recommendation query, `ProductCatalogService` runs:
  - customers who bought product X
  - other products those customers also bought
  - ranked by co-occurrence score

## Implementation Details
### Write side (OrderService)
- Added `GraphPurchaseWriter` using `Neo4j.Driver`.
- Hooked into `OrderSagaConsumer` when order is confirmed.
- Uses `MERGE` and increments `BOUGHT.count`.

### Read side (ProductCatalogService)
- Added `ProductRecommendationService` using `Neo4j.Driver`.
- Added endpoint:
  - `GET /api/products/{id}/recommendations?limit=5`
- Endpoint returns full product documents by resolving recommended IDs via repository.

## Docker Compose
- Added `neo4j:5.26` service.
- Exposed ports:
  - `7474` (browser)
  - `7687` (bolt)
- Added env vars to services:
  - `Neo4j__Uri=bolt://neo4j:7687`
  - `Neo4j__User=neo4j`
  - `Neo4j__Password=neo4jpassword`

## Files Changed
- `OrderService/OrderService.csproj`
- `OrderService/Program.cs`
- `OrderService/OrderSagaConsumer.cs`
- `OrderService/Graph/GraphPurchaseWriter.cs`
- `ProductCatalogService/ProductCatalogService.csproj`
- `ProductCatalogService/Program.cs`
- `ProductCatalogService/Data/ProductRecommendationService.cs`
- `ProductCatalogService/Controllers/ProductsController.cs`
- `project-Chinese-sale/docker-compose.yml`

## Example API
```bash
curl "http://localhost:8080/api/products/{productId}/recommendations?limit=5"
```
