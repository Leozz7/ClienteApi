# BACKEND RULES: CLIENTE API

## ARCHITECTURE AND PATTERNS
- Use Clean Architecture, Domain-Driven Design (DDD), and SOLID principles.
- Use CQRS pattern with MediatR.
- Framework: .NET 9.
- Database: SQLite.
- Testing: xUnit, Moq, FluentAssertions.

## LAYER CONSTRAINTS
- DOMAIN: Must be framework-agnostic. Contains Entities, Value Objects, Enums, Domain Exceptions, and Repository Interfaces.
  - CNPJ must be a Value Object with mathematical validation.
  - Entities must encapsulate their rules (e.g., CNPJ is immutable after creation).
  - Use Soft Delete (e.g., `IsActive` or `DeletedAt` property).
- APPLICATION: Contains MediatR Commands/Queries, Handlers, DTOs, and Validators.
  - Handlers orchestrate domain logic and repository calls.
  - No database logic here.
- INFRASTRUCTURE: Contains DbContext, Entity Framework Core Configurations, and Repository Implementations.
  - Ensure Soft Deleted records are filtered out globally or in repositories.
- API: Contains Controllers.
  - Controllers must ONLY act as HTTP orchestrators routing requests to MediatR.
  - Return HTTP 201 with `Location` header for creations.
  - Return HTTP 204 for updates/deletions.
  - Return HTTP 404 for not found.

## ERROR HANDLING
- Use RFC 7807 Problem Details for all errors.
- Return HTTP 400 for validation errors.
- Return HTTP 409 for conflicts (e.g., duplicated CNPJ).
- Handle CNPJ duplication as a domain/business rule, not just a database constraint.

## CODING STANDARDS
- Classes, Interfaces, Enums, Methods, Records: PascalCase.
- Interfaces: Prefix 'I'.
- Private fields, local variables, parameters: camelCase (prefix '_' for private fields).
- Do not use decorative banners in comments.
- Code must be self-documenting. Comment only non-obvious business decisions.
