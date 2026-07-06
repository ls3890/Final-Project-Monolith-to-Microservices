# Neo4j Recommendations Evidence Checklist

## 1) Start stack
```bash
docker compose -f docker-compose.yml up --build
```

## 2) Verify Neo4j is running
```bash
docker compose -f docker-compose.yml logs neo4j --tail 100
```
Expected: bolt/http listeners are started.

Optional browser check:
- Open `http://localhost:7474`
- Login: `neo4j / neo4jpassword`

## 3) Generate purchase graph data
- Create several confirmed orders with overlapping customers/products.
- Ensure order status becomes `Confirmed`.

## 4) Verify write-side graph logs
Check `OrderService` logs for:
- `Order confirmed`
- `Graph purchase recorded`

```bash
docker compose -f docker-compose.yml logs -f orderservice
```

## 5) Verify graph data directly in Neo4j
Run in Neo4j browser:
```cypher
MATCH (c:Customer)-[r:BOUGHT]->(p:Product)
RETURN c.id, p.id, r.count
ORDER BY c.id, p.id;
```

## 6) Verify recommendations endpoint
```bash
curl "http://localhost:8080/api/products/{productId}/recommendations?limit=5"
```

Expected:
- Returns products other customers also bought with queried product.

## 7) Screenshots to include
- Neo4j service healthy/startup logs
- Orderservice graph write log
- Neo4j browser query result
- Recommendations API response

## 8) Stop
```bash
docker compose -f docker-compose.yml down
```
