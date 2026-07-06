# ADR-001: Keep OrderService on SQL Server (Relational)

## Status
Accepted

## Context
Order data includes financial semantics (totals, status transitions, transactional updates) and must remain correct under concurrency and failures.

## Decision
OrderService uses SQL Server with relational modeling.

## Rationale (Databases Vocabulary)
- ACID: Required for durable and consistent order state changes.
- Consistency model: Strong consistency for transactional operations.
- CAP: In distributed trade-offs, this choice prioritizes consistency for order writes.
- BASE: Not chosen for core order state, because eventual consistency is risky for money-sensitive records.

## Consequences
- Pros:
  - Reliable transactional semantics.
  - Mature tooling, indexing, and SQL query capabilities.
- Cons:
  - Schema migrations needed for structural changes.
  - Vertical scaling pressure on hot transactional workloads.

## Alternatives Considered
- NoSQL document for orders: rejected due to weaker transactional guarantees for this domain.
