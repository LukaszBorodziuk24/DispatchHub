# ADR 0002: Apply Clean Architecture Within Modules

## Status

Accepted — documented retrospectively.

## Context

Each business module requires a maintainable structure that separates business rules, application use cases, infrastructure concerns, and external interfaces.

Business logic should remain independent of databases, frameworks, and delivery mechanisms.

## Decision

Business modules will follow Clean Architecture principles, using separate class library projects for the following layers:

- Domain — business entities, value objects, and business rules.
- Application — use cases, application contracts, and orchestration.
- Infrastructure — persistence and external service implementations.
- Presentation — API endpoints and HTTP-specific concerns.

Project dependencies must follow these rules:

- Domain does not depend on other module layers.
- Application depends on Domain.
- Infrastructure depends on Application and, when necessary, Domain.
- Presentation depends on Application.
- The API host acts as the composition root.

## Consequences

### Positive

- Business logic remains independent of infrastructure.
- Improved testability and maintainability.
- Explicit separation of responsibilities.
- Infrastructure implementations can be replaced without changing business rules.

### Negative

- Increased number of projects and abstractions.
- Additional mapping and dependency registration.
- Greater initial implementation complexity.