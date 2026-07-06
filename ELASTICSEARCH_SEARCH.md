# Elasticsearch Product Search

## Goal
Add full-text product search using Elasticsearch in `ProductCatalogService`.

## Implementation Summary
- Added Elasticsearch .NET client package.
- Added `IProductSearchService` + `ProductSearchService`.
- Added indexing hooks in product lifecycle:
  - Create -> index document
  - Update -> reindex document
  - Delete -> remove document from index
- Added search endpoint:
  - `GET /api/products/search?q=<term>&category=<optional>&size=<optional>`

## Configuration
`ProductCatalogService` supports:
- `ElasticSearch__Url` (default: `http://elasticsearch:9200`)
- `ElasticSearch__Index` (default: `products`)

## Docker Compose Changes
- Added `elasticsearch` service (`docker.elastic.co/elasticsearch/elasticsearch:8.14.3`)
- Added volume `elastic-data`
- Wired `productcatalogservice` env vars and dependency on Elasticsearch

## Files Changed
- `ProductCatalogService/ProductCatalogService.csproj`
- `ProductCatalogService/Data/ProductSearchService.cs`
- `ProductCatalogService/Program.cs`
- `ProductCatalogService/Controllers/ProductsController.cs`
- `project-Chinese-sale/docker-compose.yml`

## Example Requests
Create product:
```bash
curl -X POST http://localhost:8080/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Gift Basket Deluxe","price":99.9,"category":"Gifts"}'
```

Search:
```bash
curl "http://localhost:8080/api/products/search?q=gift"
curl "http://localhost:8080/api/products/search?q=gift&category=Gifts&size=10"
```
