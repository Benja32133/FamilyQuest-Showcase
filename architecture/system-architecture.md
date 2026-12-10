# System Architecture

[Back to project overview](../README.md)

## 1. Architecture overview

FamilyQuest is built as a modular, layered monolith using C# and .NET 10.

The architecture is designed to support incremental development while maintaining clear boundaries between business logic, application contracts, infrastructure and presentation.

Rather than introducing microservices prematurely, the application is initially developed as a single deployable system with separated internal responsibilities.

## 2. Architecture diagram

```mermaid
flowchart TD
    User["Web Browser / Mobile Browser"]
    Web["Presentation - Blazor"]
    App["Application - Contracts and DTOs"]
    Domain["Domain - Business Entities"]
    Infra["Infrastructure - Implementations"]
    DB[("Microsoft SQL Server")]

    User --> Web
    Web --> App
    Web --> Infra
    Infra --> App
    Infra --> Domain
    App --> Domain
    Infra --> DB
```

The arrows represent dependencies and external system connections.

## 3. Solution structure

| Project | Responsibility |
|---|---|
| FamilyQuest.Domain | Domain entities and business concepts |
| FamilyQuest.Application | Interfaces, DTOs and application contracts |
| FamilyQuest.Infrastructure | Persistence and service implementations |
| FamilyQuest.Web | Presentation and application configuration |
| FamilyQuest.Domain.Tests | Domain-level test project |
| FamilyQuest.IntegrationTests | Database and security integration tests |

## 4. Domain layer

The Domain project contains the core business entities and enumerations.

Current entities include:

- Family
- FamilyMember
- Child
- AuditLog

The Domain layer does not depend on the presentation layer or Entity Framework Core.

This allows business concepts to remain independent of the selected database and user interface technologies.

## 5. Application layer

The Application project defines contracts used by the rest of the system.

Its responsibilities include:

- Service interfaces
- Data Transfer Objects (DTOs)
- Security abstractions
- Audit logging contracts
- Application-level constants

Examples of existing interfaces:

- IFamilyService
- ICurrentUserService
- IAuditLogService

DTOs provide controlled data structures between the application and presentation layers instead of exposing database entities directly to the user interface.

## 6. Infrastructure layer

The Infrastructure project implements application contracts and handles communication with external infrastructure.

Current responsibilities include:

- Entity Framework Core
- SQL Server persistence
- Database migrations
- Entity configurations
- ASP.NET Core Identity
- Family service implementation
- Audit logging implementation

Database configuration is separated into dedicated entity configuration classes.

The application uses IDbContextFactory to create short-lived database contexts, which is particularly relevant in a Blazor Interactive Server application.

## 7. Presentation layer

The Web project is implemented using Blazor Interactive Server.

Its responsibilities include:

- Razor components
- Responsive layouts
- Navigation
- User interaction
- Authentication integration
- Authorization policies
- Dependency injection configuration

The application currently separates parent and platform administrator access.

A dedicated child experience is planned.

## 8. Dependency injection

FamilyQuest uses the built-in .NET dependency injection container.

Application interfaces are registered with their corresponding implementations at the composition root.

This reduces direct coupling between UI components and infrastructure implementations and allows dependencies to be substituted during testing.

## 9. Example application flow

The following diagram illustrates the successful family creation workflow.

```mermaid
sequenceDiagram
    actor Parent
    participant UI as Blazor UI
    participant Service as FamilyService
    participant Audit as AuditLogService
    participant DB as SQL Server

    Parent->>UI: Create family
    UI->>Service: CreateFamilyAsync
    Service->>DB: Validate user and permissions
    Service->>Service: Validate request
    Service->>Audit: Create audit entry
    Audit-->>Service: AuditLog entity
    Service->>DB: Save family, membership and audit entry
    DB-->>Service: Commit successful
    Service-->>UI: FamilyDto
    UI-->>Parent: Display family
```

Family creation, owner membership and the corresponding audit record are persisted together through a single SaveChangesAsync operation.

This provides transactional consistency between the business operation and its audit record.

## 10. Data isolation

FamilyQuest is designed as a multi-tenant application where a family represents a logical tenant.

Multiple families share the same database.

Access to family-specific resources is restricted through server-side membership validation and scoped database queries.

The existing family service enforces this boundary.

Future services must follow the same authorization principles.

## 11. Architectural decisions

| Decision | Motivation |
|---|---|
| Layered architecture | Separation of responsibilities |
| Modular monolith | Reduced initial operational complexity |
| Blazor Interactive Server | Integrated C# frontend and backend development |
| SQL Server | Relational consistency and transaction support |
| Entity Framework Core | Maintainable persistence and schema migrations |
| ASP.NET Core Identity | Established authentication foundation |
| Dependency injection | Reduced coupling and improved testability |
| SQL Server integration tests | Verification against the actual database engine |

## 12. Trade-offs and limitations

The current architecture intentionally prioritizes maintainability and manageable development complexity.

Known considerations include:

- Blazor Interactive Server requires an active server connection for interactive functionality.
- A shared database requires consistent tenant isolation across all services.
- The modular monolith is deployed as a single application.
- Integration tests require access to a SQL Server instance.
- Production security hardening is not yet complete.

These considerations will be evaluated as the application evolves.

## 13. Future architecture

Planned extensions include:

- Restricted child authentication
- Task and reward management
- Subscription management
- Stripe integration
- Controlled customer support access
- Progressive Web App support
- Automated CI/CD pipelines
- Separate deployment environments
- Monitoring and operational logging

These features are planned and are not represented as completed functionality.

## 14. Development approach

FamilyQuest is developed incrementally.

Each milestone focuses on establishing functionality, validating security boundaries and introducing tests before expanding the application further.

The architecture is intended to evolve alongside the actual requirements of the product.

---

This document is maintained as part of the FamilyQuest technical showcase.
