# ADR 0007: Introduce Pipeline Behaviors

## Status

Accepted

## Context

Application handlers contain repetitive validation logic.
This increases duplication and makes cross-cutting concerns
harder to manage consistently.

The custom Mediator provides a centralized request execution
mechanism that can be extended to address these concerns.

## Decision

Introduce generic pipeline behaviors through the
IPipelineBehavior<TRequest, TResponse> abstraction.

The Mediator resolves registered behaviors through dependency
injection and composes them into an execution pipeline.

Behaviors execute in registration order and can either invoke
the next pipeline element or short-circuit execution.

Introduce a reusable ValidationBehavior that:

- Executes all registered FluentValidation validators.
- Collects validation errors into structured application errors.
- Prevents handler execution when validation fails.
- Supports both Result and Result<T> responses.
- Preserves cancellation token and exception propagation.

Introduce the IFailureResult<TSelf> interface with a static
abstract factory method to enable generic failure creation.

ValidationBehavior is registered as an open generic service.
Responses that do not implement IFailureResult<TSelf> are
not processed by this behavior.

Remove explicit request validation from application handlers.
Domain invariants and business rules remain unchanged.

Pipeline abstractions reside in BuildingBlocks.Application,
while their implementations reside in BuildingBlocks.Infrastructure.

## Alternatives Considered

- Keep explicit validation inside application handlers.
- Implement validation using ASP.NET Core middleware.
- Introduce an external mediator library.

## Consequences

### Positive

- Reduced duplication in application handlers.
- Consistent request validation across modules.
- Clear separation of cross-cutting concerns.
- Extensible request execution pipeline.
- Preserved application and HTTP response contracts.

### Negative

- Increased infrastructure complexity.
- Additional runtime dependency resolution.
- Execution order depends on dependency injection registration.
- Validation is skipped for incompatible response types.
- Pipeline execution requires dedicated tests.