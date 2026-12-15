# ADR 0005: Adopt Result Pattern

## Status

Accepted

## Context

Application handlers previously used exceptions to represent
validation failures and nullable return values to indicate
missing resources.

This made expected application failures less explicit and
introduced exception-based control flow.

## Decision

Introduce a shared Result Pattern in BuildingBlocks.Application
using the following types:

- `Result`
- `Result<T>`
- `Error`
- `ErrorType`

Application handlers return results representing either successful
operations or expected failures.

Errors contain a code, message, category and an optional
property name.

The supported error categories are:

- Validation
- NotFound
- Conflict

Results support multiple errors and enforce consistent success
and failure states.

FluentValidation failures are converted into application errors
instead of throwing validation exceptions.

HTTP error mapping is handled in the Presentation layer using
ProblemDetails and ValidationProblemDetails.

The HTTP mapper rejects mixed error categories to ensure
unambiguous HTTP status code selection. This restriction is
not enforced by the shared Result types.

Unexpected technical exceptions continue to propagate to the
global exception handling mechanism.

Domain invariants and domain guards remain unchanged.

## Consequences

### Positive

- Explicit application operation outcomes.
- Reduced exception-based control flow.
- Consistent representation of expected failures.
- Support for multiple validation errors.
- Separation of application errors from HTTP concerns.
- Improved readability of application contracts.

### Negative

- Additional shared abstractions.
- Callers must handle success and failure states explicitly.
- Existing handler tests require adaptation.
- HTTP mapping requires an explicit error category policy.