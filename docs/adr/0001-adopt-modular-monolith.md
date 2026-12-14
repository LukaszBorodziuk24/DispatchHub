# ADR 0001: Adopt Modular Monolith Architecture

## Status

Accepted — documented retrospectively.

## Context

DispatchHub consists of multiple business areas, including shipments, identity, courier dispatch, tracking, and notifications.

The system requires clear module boundaries while avoiding the operational complexity of independently deployed microservices.

## Decision

DispatchHub will use a Modular Monolith architecture with a single ASP.NET Core host.

Each business module will:

- Own its business logic and data.
- Maintain clearly defined boundaries.
- Expose explicit contracts for communication with other modules.
- Avoid direct access to the internal implementation and persistence of other modules.

## Consequences

### Positive

- Simplified deployment and local development.
- Clear separation of business responsibilities.
- Reduced operational complexity compared to microservices.
- Potential for future extraction of individual modules into independent services.

### Negative

- Modules share the same application process.
- Independent deployment and scaling of modules are limited.
- Module boundaries must be actively maintained.