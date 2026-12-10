# FamilyQuest

### A modern family management SaaS platform

![Status](https://img.shields.io/badge/Status-In%20Development-orange)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![C#](https://img.shields.io/badge/Language-C%23-239120)
![Blazor](https://img.shields.io/badge/Frontend-Blazor-512BD4)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927)
![Tests](https://img.shields.io/badge/Testing-xUnit-blue)

---

## About the project

FamilyQuest is an independently developed SaaS platform designed to make everyday family life more engaging through gamification, task management and reward systems.

The platform aims to give parents a structured way to manage everyday responsibilities while motivating children through achievements, experience points and rewards.

Beyond the product itself, FamilyQuest is a practical exploration of building a maintainable, secure and scalable software solution from the ground up.

The project is currently under active development.

## About the developer

I am a recently graduated Computer Science (Datamatiker) developer with a particular interest in C#, .NET and software architecture.

FamilyQuest is my personal software project, where I continue to develop my technical skills by working with real-world software challenges, including architecture, security, database design, testing and user experience.

## Technology stack

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET 10 | Application framework |
| Blazor Interactive Server | Web application and user interface |
| SQL Server | Relational database |
| Entity Framework Core | Data access and migrations |
| ASP.NET Core Identity | Authentication and user management |
| xUnit | Automated testing |
| Git & GitHub | Version control |
| CSS | Responsive design system |

## Software architecture

FamilyQuest follows a layered architecture with a clear separation of responsibilities.

```mermaid
flowchart TD
    Web["FamilyQuest.Web"]
    Application["FamilyQuest.Application"]
    Domain["FamilyQuest.Domain"]
    Infrastructure["FamilyQuest.Infrastructure"]
    Database[("SQL Server")]

    Web --> Application
    Web --> Infrastructure
    Infrastructure --> Application
    Infrastructure --> Domain
    Application --> Domain
    Infrastructure --> Database
```

## Technical documentation

Explore the technical foundation of FamilyQuest:

| Documentation | Description |
|---|---|
| [System Architecture](architecture/system-architecture.md) | Software architecture, dependencies and application flows |
| [Database Design](architecture/database-design.md) | Entity relationships, constraints, multi-tenancy and persistence |
| [Security Architecture](architecture/security.md) | Authentication, authorization, tenant isolation and audit logging |
| [Testing Strategy](architecture/testing-strategy.md) | Automated testing, isolated SQL Server databases and security verification |
| [Architectural Decisions](architecture/technical-decisions.md) | Technical decisions, alternatives, reasoning and trade-offs |

Documentation is maintained alongside the ongoing development of FamilyQuest.

## Selected code examples

Explore selected implementations from the FamilyQuest codebase.

| Code example | Demonstrated skills |
|---|---|
| [Transactional Audit Logging](code-examples/TransactionalAuditLogging.cs) | EF Core, transactions and data integrity |
| [Family Authorization](code-examples/FamilyAuthorization.cs) | LINQ, authorization and tenant isolation |
| [Family Authorization Tests](code-examples/FamilyAuthorizationTests.cs) | xUnit, integration testing and security |
| [Test Database Infrastructure](code-examples/TestDatabase.cs) | SQL Server, migrations and asynchronous resource management |

[Explore all code examples](code-examples/README.md)

The examples are selected excerpts from the actual application.
The complete source code is maintained in a private repository.
### Domain

Contains domain entities, enums and core business concepts.

### Application

Defines application contracts, service interfaces, DTOs and security abstractions.

### Infrastructure

Handles database persistence, Entity Framework Core, Identity and service implementations.

### Web

Contains the Blazor user interface, layouts, components and application configuration.

## Solution structure

```text
FamilyQuest/
├── FamilyQuest.Domain
├── FamilyQuest.Application
├── FamilyQuest.Infrastructure
├── FamilyQuest.Web
├── FamilyQuest.Domain.Tests
└── FamilyQuest.IntegrationTests
```

## Security by design

Security is considered throughout the development process rather than being added as an afterthought.

The current implementation includes:

- ASP.NET Core Identity authentication
- Policy-based authorization
- Separation of platform administrators and parents
- Family-level data isolation
- Server-side authorization checks
- Database-level constraints
- Automated authorization tests
- Transactional audit logging for family creation

Additional security measures are planned before production deployment.

## Audit logging

FamilyQuest includes an audit logging foundation designed to provide traceability for important application events.

The audit logging model supports:

- Actor identification
- Event categorization
- Action tracking
- Event outcomes
- UTC timestamps
- Resource references
- Correlation identifiers

Successful family creation and its corresponding audit entry are persisted within the same database transaction.

This ensures that the business operation and its audit record are committed together.

Further security events and retention policies are currently being developed.

## Testing strategy

The project uses automated testing to verify application behaviour and security boundaries.

Integration tests use isolated SQL Server test databases rather than relying exclusively on in-memory database providers.

Current test coverage includes scenarios such as:

- Authorized family access
- Unauthorized family access
- Family membership validation
- Administrator access restrictions
- Anonymous user restrictions
- Database persistence
- Database migrations

The testing strategy will expand as additional functionality is implemented.

## User interface

FamilyQuest uses a responsive Blazor interface with a shared design system.

The interface is designed for both desktop and mobile devices.

Current UI foundations include:

- Parent dashboard
- Family onboarding
- Family selection
- Responsive navigation
- Reusable UI components
- Shared design tokens

Screenshots will be added as development progresses.

## Development roadmap

### Implemented

- [x] Layered solution architecture
- [x] SQL Server integration
- [x] Entity Framework Core migrations
- [x] Authentication foundation
- [x] Family creation
- [x] Family membership management foundation
- [x] Family-level authorization
- [x] Responsive design system
- [x] Automated security integration tests
- [x] Audit logging foundation

### In development

- [ ] Extended audit logging
- [ ] Audit logging integration tests
- [ ] Data retention policies
- [ ] Platform administration dashboard

### Planned

- [ ] Child profile management
- [ ] Restricted child authentication
- [ ] Task management
- [ ] Recurring tasks
- [ ] Task approval workflow
- [ ] Experience points and progression
- [ ] Virtual reward system
- [ ] Gamification
- [ ] Secure customer support access
- [ ] Stripe subscription integration
- [ ] Progressive Web App support
- [ ] CI/CD pipelines
- [ ] Staging and production environments
- [ ] Production security hardening
- [ ] Public demonstration environment

## Development history

FamilyQuest is developed incrementally through structured development milestones.

The project maintains a changelog documenting implemented functionality, architectural improvements, security enhancements and upcoming development priorities.

[View the full changelog](CHANGELOG.md)

The application is currently in pre-release development.

## Development philosophy

The project is developed incrementally with an emphasis on:

- Separation of concerns
- Maintainability
- Security
- Data integrity
- Automated testing
- Reusable components
- Long-term extensibility

Each development milestone is intended to establish a reliable foundation for the next.

## Repository purpose

This repository serves as a public technical showcase of FamilyQuest.

It will contain selected code examples, architecture documentation, screenshots and development insights.

The complete application source code is maintained in a separate private repository.

## Project status

FamilyQuest is an ongoing personal software project and is not yet available as a production service.

---

**Built with C#, .NET and a curiosity for how good software is put together.**
