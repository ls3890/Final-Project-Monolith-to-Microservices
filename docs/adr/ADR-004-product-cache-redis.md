# ADR-004: Use Redis as Distributed Cache for Product Reads

## Status
Accepted

## Context
Product reads are frequent and repetitive. Reducing latency and offloading primary catalog DB improves throughput.

## Decision
Use Redis (key-value) with cache-aside strategy in ProductCatalogService.

## Rationale (Databases Vocabulary)
- BASE-style behavior is acceptable for cache layer.
- Consistency model: Eventual consistency is acceptable for cached reads with explicit invalidation.
- CAP: Cache favors availability and low latency under normal operation.
- ACID: Not required for cache entries; source of truth remains MongoDB.

## Invalidation Strategy
- On product update/delete: remove old cache key and repopulate on next read (or set updated value).
- TTL: 10 minutes per cached product entry.

## Consequences
- Pros:
  - Faster product read response times.
  - Lower MongoDB load on repeated lookups.
- Cons:
  - Potential stale reads during short windows.
  - Additional operational component to monitor.

## Alternatives Considered
- No cache: rejected due to avoidable read amplification on catalog DB.
