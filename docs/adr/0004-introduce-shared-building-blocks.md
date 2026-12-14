# ADR 0004: Introduce Shared Building Blocks

## Status

Accepted.

## Context

Multiple business modules require common technical abstractions and reusable mechanisms.

Implementing these mechanisms independently in every module would introduce code duplication and inconsistent behavior. Placing shared mechanisms inside a business module would create unnecessary dependencies between modules.

## Decision

Introduce a dedicated BuildingBlocks directory containing shared class library projects.

Shared projects will be organized according to their architectural responsibilities and introduced only when needed.

Initially, BuildingBlocks.Application will provide a generic asynchronous request handler abstraction.

The following rules apply:

- Business modules may depend on appropriate Building Blocks projects.
- Building Blocks must not depend on business modules.
- Module-specific business logic must remain within its owning module.
- Shared abstractions must have a justified reuse scenario.
- Dependencies must respect Clean Architecture principles.
- BuildingBlocks.Application must remain independent of ASP.NET Core and Entity Framework Core.

Additional shared projects and mechanisms will be introduced incrementally as requirements emerge.

## Consequences

### Positive

- Reduced duplication of technical mechanisms.
- Consistent application contracts across modules.
- Reusable abstractions without direct dependencies between business modules.
- Foundation for shared request dispatching and pipeline mechanisms.

### Negative

- Changes to shared abstractions may affect multiple modules.
- Additional shared project dependencies.
- Risk of premature abstraction and excessive centralization.