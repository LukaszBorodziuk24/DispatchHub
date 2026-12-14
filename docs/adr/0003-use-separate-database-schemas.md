# ADR 0003: Use Separate Database Schemas per Module

## Status

Accepted — documented retrospectively.

## Context

DispatchHub requires data ownership boundaries between business modules while maintaining a manageable database infrastructure.

Using a separate relational database server for every module would introduce unnecessary operational complexity at the current stage of development.

## Decision

Modules using SQL Server will share a single relational database while maintaining separate database schemas.

Each relational module will own:

- Its database schema.
- Its Entity Framework Core DbContext.
- Its database migrations.
- Its migration history table.
- Its persistence models and repositories.

Modules must not directly access tables or repositories owned by other modules.

Alternative storage technologies may be introduced where justified by module-specific requirements.

## Consequences

### Positive

- Explicit data ownership.
- Simplified database infrastructure.
- Independent persistence models and migrations.
- Reduced coupling between business modules.

### Negative

- Modules share database resources and availability.
- Schema separation alone does not enforce complete data isolation.
- Cross-module consistency requires explicit coordination.