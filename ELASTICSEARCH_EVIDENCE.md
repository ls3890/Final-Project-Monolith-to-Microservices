# Elasticsearch Search Evidence Checklist

## 1) Start stack
```bash
docker compose -f docker-compose.yml up --build
```

## 2) Confirm Elasticsearch is up
```bash
docker compose -f docker-compose.yml logs elasticsearch --tail 100
curl http://localhost:9200
```

Expected: cluster info JSON.

## 3) Create sample products
Send 3-5 products through API (`/api/products`).

## 4) Verify index/write path
Check ProductCatalogService logs for successful request handling during create/update.

## 5) Search evidence
Run:
```bash
curl "http://localhost:8080/api/products/search?q=gift"
curl "http://localhost:8080/api/products/search?q=deluxe"
curl "http://localhost:8080/api/products/search?q=gift&category=Gifts"
```

Capture response payloads showing relevant products.

## 6) Optional direct index check
```bash
curl http://localhost:9200/products/_search?q=gift&pretty
```

## 7) Screenshots to include
- Elasticsearch startup healthy log
- Search API request and response
- Category-filtered result

## 8) Stop
```bash
docker compose -f docker-compose.yml down
```
