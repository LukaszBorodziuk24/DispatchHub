# ADR 0006: Introduce Custom Mediator

## Status

Accepted

## Context

Presentation controllers previously depended directly on concrete application handlers.

As the number of commands and queries grows, this increases the number of controller dependencies and makes introducing cross-cutting concerns more difficult.

A centralized request dispatch mechanism is needed to decouple controllers from concrete handlers and provide a foundation for future pipeline behaviors.

## Decision

Introduce a lightweight custom Mediator instead of using an external mediator library.

Define the following contracts in BuildingBlocks.Application:

- `IRequest<TResponse>`
- `IRequestHandler<TRequest, TResponse>`
- `IMediator`

Requests explicitly declare their response types, and handlers are constrained to implement the corresponding request contracts.

The mediator implementation resides in BuildingBlocks.Infrastructure to keep Application independent of dependency injection packages.

The mediator uses reflection to construct handler types, `IServiceProvider` to resolve handlers, and dynamic dispatch to invoke them.

The use of the Service Locator mechanism is deliberately restricted to the mediator. Although generally discouraged in business components, dynamic dependency resolution is justified by the mediator's responsibility.

The mediator is registered with a scoped lifetime. Each module remains responsible for registering its own handlers.

Controllers communicate with application handlers through `IMediator`.

Handlers remain public to support dynamic dispatch. Direct handler usage from Presentation will be restricted through future architecture tests.

Pipeline behaviors, automatic handler discovery and dispatch caching are deferred.

## Alternatives Considered

### Direct handler injection

Simpler for small applications, but increases controller dependencies and makes centralized cross-cutting behavior more difficult.

### External mediator library

Provides mature dispatch and pipeline mechanisms but introduces an external dependency and reduces the opportunity to understand the underlying implementation.

### Custom mediator with factories or typed wrappers

Provides alternatives to dynamic dispatch but introduces additional abstractions and implementation complexity.

## Consequences

### Positive

- Reduced coupling between controllers and concrete handlers.
- Explicit and strongly typed request-response contracts.
- Centralized request dispatch.
- Foundation for pipeline behaviors.
- Independence from external mediator libraries.
- Module-specific handler registration.

### Negative

- Additional architectural abstractions.
- Runtime dependency resolution and method binding.
- Reflection and dynamic dispatch overhead.
- Missing handler registrations are detected at runtime.
- Public handler visibility does not prevent direct usage at compile time.
- Responsibility for maintaining the custom mediator implementation.