# ADR-002: Use MongoDB for ProductCatalogService

## Status
Accepted

## Context
Product catalog entities vary across categories and evolve frequently (new attributes, optional fields, changing structures).

## Decision
ProductCatalogService uses MongoDB (document database).

## Rationale (Databases Vocabulary)
- BASE: Acceptable for catalog read-heavy use cases where strict cross-document transactions are less critical.
- Consistency model: Eventual consistency is acceptable for many catalog scenarios.
- CAP: Preference leans toward availability and partition tolerance for distributed read scenarios.
- ACID: Full relational ACID across many related tables is less important for this bounded context.

## Consequences
- Pros:
  - Flexible schema for category-specific attributes.
  - Faster iteration without heavy migration workflows.
- Cons:
  - Less natural fit for complex relational joins.
  - Requires careful indexing and validation policy discipline.

## Alternatives Considered
- SQL relational catalog: rejected due to high schema friction for variable attributes.
