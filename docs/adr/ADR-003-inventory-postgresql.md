# ADR-003: Keep InventoryService on PostgreSQL (Relational)

## Status
Accepted

## Context
Inventory requires safe stock updates, clear constraints, and predictable query semantics for reserve/reject logic.

## Decision
InventoryService uses PostgreSQL with relational schema.

## Rationale (Databases Vocabulary)
- ACID: Important for reliable stock decrement and consistency under concurrency.
- Consistency model: Strong consistency preferred for inventory correctness.
- CAP: Favor consistency for reservation decisions over loose eventual convergence.
- BASE: Not ideal for authoritative inventory state transitions.

## Consequences
- Pros:
  - Strong transactional guarantees.
  - Good performance and reliability for constrained updates.
- Cons:
  - Less flexible schema compared to document stores.
  - Requires migrations for structural changes.

## Alternatives Considered
- Key-value only inventory: rejected due to query and integrity limitations for reservation workflows.
