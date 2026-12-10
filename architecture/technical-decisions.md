# Architectural Decision Records (ADR)

[Back to project overview](../README.md)

## Introduction

This document records significant architectural and technical decisions made during the development of FamilyQuest.

The purpose is to explain not only which technologies and architectural approaches are used, but also why they were selected, which alternatives were considered and which trade-offs are accepted.

Architectural decisions may evolve as the application grows and new requirements emerge.

---

## ADR-001: Layered Architecture

**Status:** Implemented

### Context

FamilyQuest is intended to evolve into a maintainable SaaS platform with multiple business areas and increasing application complexity.

Combining presentation, business logic and database access within a single project would make responsibilities harder to separate as the application grows.

### Decision

Organize the solution into four primary application projects:

- Domain
- Application
- Infrastructure
- Web

### Alternatives

- Single-project architecture
- Vertical Slice Architecture
- Strict Clean Architecture

### Benefits

- Clear separation of responsibilities
- Reduced coupling
- Improved testability
- Independent domain concepts
- More structured development

### Trade-offs

- Additional projects and abstractions
- Increased initial setup complexity
- More navigation between projects

---

## ADR-002: Modular Monolith

**Status:** Accepted - initial architecture implemented

### Context

FamilyQuest is independently developed and does not currently require independently deployed business services.

### Decision

Develop the application as a single deployable system with separated internal responsibilities.

Business modules will be introduced incrementally.

### Alternatives

- Microservices
- Distributed service architecture
- Multiple independently deployed applications

### Benefits

- Reduced operational complexity
- Simpler deployment
- Easier local development
- Simplified transaction management
- Lower initial infrastructure requirements

### Trade-offs

- Application components are deployed together
- Independent scaling of business modules is limited
- Internal boundaries must be maintained deliberately

Microservices may be reconsidered if actual operational requirements justify the additional complexity.

---

## ADR-003: Blazor Interactive Server

**Status:** Implemented

### Context

The application requires a responsive web interface while allowing efficient development within the .NET ecosystem.

### Decision

Use Blazor Interactive Server as the primary presentation technology.

### Alternatives

- Blazor WebAssembly
- ASP.NET Core MVC
- React with a separate .NET API
- Angular with a separate .NET API

### Benefits

- C# across application layers
- Integrated authentication
- Reusable Razor components
- Reduced need for a separate frontend API
- Direct integration with application services

### Trade-offs

- Interactive functionality requires a server connection
- Server resources are required for active circuits
- Network latency can affect interaction
- Offline functionality is limited

---

## ADR-004: Microsoft SQL Server

**Status:** Implemented

### Context

FamilyQuest requires structured relational data, consistent transactions and reliable relationships between business entities.

### Decision

Use Microsoft SQL Server as the primary database engine.

### Alternatives

- PostgreSQL
- MySQL
- SQLite
- Document-oriented databases

### Benefits

- Relational integrity
- Transaction support
- Mature database tooling
- Strong integration with Entity Framework Core
- Established indexing capabilities

### Trade-offs

- Hosting and licensing considerations
- Database administration requirements
- Higher infrastructure requirements than lightweight databases

Production database licensing and hosting will be evaluated before deployment.

---

## ADR-005: Entity Framework Core

**Status:** Implemented

### Context

The application requires a maintainable persistence layer and controlled database schema evolution.

### Decision

Use Entity Framework Core for database access, entity mapping and migrations.

### Alternatives

- Dapper
- Raw ADO.NET
- Stored procedure-based persistence

### Benefits

- Strongly typed database queries
- LINQ integration
- Database migrations
- Relationship configuration
- Change tracking
- Transactional persistence

### Trade-offs

- ORM abstraction overhead
- Generated SQL requires monitoring
- Query performance must be evaluated
- Complex queries may require optimization

---

## ADR-006: ASP.NET Core Identity

**Status:** Implemented

### Context

FamilyQuest requires secure account management and authentication for parents and platform administrators.

### Decision

Use ASP.NET Core Identity rather than implementing a custom password-based authentication system.

### Alternatives

- Custom authentication
- External identity providers
- Managed authentication services

### Benefits

- Established password hashing
- Account management
- Role management
- Cookie-based authentication
- Account lockout support
- Multi-factor authentication capabilities

### Trade-offs

- Framework-specific conventions
- Configuration complexity
- Custom account workflows require careful integration

Production email delivery and mandatory administrator MFA remain outstanding.

---

## ADR-007: Shared Database Multi-Tenancy

**Status:** Implemented for existing family operations

### Context

FamilyQuest must support multiple independent families while keeping infrastructure manageable during early development.

### Decision

Use a shared database with family-level logical tenant isolation.

Family-specific data access is restricted through membership validation and scoped queries.

### Alternatives

- Separate database per family
- Separate schema per family
- Dedicated infrastructure per tenant

### Benefits

- Simplified infrastructure
- Lower initial operational costs
- Centralized migrations
- Easier platform maintenance

### Trade-offs

- Authorization must be consistently enforced
- Incorrect queries may introduce cross-tenant exposure
- Tenant-specific restoration is more complex
- Shared resources may create performance contention

Future services must preserve the established tenant authorization boundaries.

---

## ADR-008: Separation of User Roles

**Status:** Parent and administrator separation implemented

### Context

Parents, children and platform administrators require fundamentally different permissions.

### Decision

Separate platform-level administration from family-specific permissions.

Child authentication will use a dedicated restricted authentication model.

### Alternatives

- A single global role hierarchy
- Shared authentication privileges
- Unrestricted administrator access

### Benefits

- Least privilege
- Clear authorization boundaries
- Family-specific permissions
- Reduced unnecessary administrative access
- Support for future restricted child sessions

### Trade-offs

- Additional authorization complexity
- More security scenarios to test
- Separate account and session workflows

Child authentication remains planned.

---

## ADR-009: Real Database Integration Testing

**Status:** Implemented

### Context

Database behavior is important to FamilyQuest because the application depends on relationships, constraints, authorization queries and transactional persistence.

### Decision

Use isolated SQL Server databases for integration tests.

### Alternatives

- EF Core InMemory provider
- SQLite in-memory databases
- Mocked persistence services

### Benefits

- Tests against the actual database engine
- Verification of migration behavior
- Real relational query execution
- Independent test data
- More representative persistence testing

### Trade-offs

- Longer execution time
- SQL Server infrastructure required
- Additional database setup and cleanup
- More complex CI configuration

Unit tests remain appropriate for isolated business rules.

---

## ADR-010: Transactional Audit Logging

**Status:** Initial implementation completed

### Context

Important business operations should have corresponding audit records.

Persisting business data and audit records independently could result in inconsistent application history.

### Decision

For successful family creation, persist the family, owner membership and corresponding audit record through the same database context and SaveChangesAsync operation.

### Alternatives

- Independent audit database writes
- External logging services
- Asynchronous event processing
- Transactional outbox

### Benefits

- Transactional consistency
- Improved traceability
- Reduced risk of missing successful operation records
- Structured audit information

### Trade-offs

- Additional database writes
- Audit persistence failures may prevent business operations from completing
- Retention policies are required
- Audit storage requires access restrictions

Successful persistence has been manually verified.

Dedicated rollback tests and additional event coverage remain outstanding.

---

## ADR-011: Short-lived Database Contexts

**Status:** Implemented

### Context

Blazor Interactive Server uses long-lived interactive circuits.

Sharing a database context across an entire circuit may introduce concurrency and entity tracking issues.

### Decision

Use IDbContextFactory to create short-lived database contexts within application service operations.

### Alternatives

- Circuit-scoped DbContext
- Manually constructed database contexts
- Repository-managed context lifetimes

### Benefits

- Explicit context lifetime
- Reduced long-lived tracking
- Independent service operations
- Improved integration test flexibility

### Trade-offs

- Additional context creation
- Explicit disposal requirements
- Transaction boundaries must be coordinated carefully

---

## ADR-012: Separate Deployment Environments

**Status:** Planned

### Context

Development, testing, demonstrations and production require different configuration and data access boundaries.

### Decision

Introduce four isolated environments:

- Development
- Staging
- Production
- Demonstration

Maintain a shared application codebase while separating environment configuration, credentials and databases.

### Alternatives

- Single shared environment
- Independent application codebases
- Direct deployment from local development

### Benefits

- Reduced deployment risk
- Controlled release testing
- Separation of customer and test data
- Safe public demonstrations
- More predictable deployment workflows

### Trade-offs

- Additional hosting costs
- Configuration management
- Deployment automation requirements
- Increased operational responsibilities

---

## ADR-013: Progressive Web App

**Status:** Planned

### Context

FamilyQuest should provide an accessible mobile experience without initially requiring separate native applications.

### Decision

Extend the existing responsive web application with Progressive Web App capabilities.

### Alternatives

- Native iOS application
- Native Android application
- .NET MAUI
- Separate cross-platform mobile application

### Benefits

- Shared application codebase
- Home screen installation
- Reduced initial development complexity
- Centralized application updates

### Trade-offs

- Platform-specific browser limitations
- Limited access to some native capabilities
- Service worker and caching complexity
- Blazor Interactive Server still requires connectivity

PWA installation does not automatically provide offline application functionality.

---

## ADR-014: Controlled Administrative Support Access

**Status:** Planned

### Context

Platform administrators may need to assist families without receiving unrestricted access to private family information.

### Decision

Introduce a dedicated support authorization model with limited scope, explicit approval, expiration, revocation and audit logging.

Administrators retain their own identity during support sessions.

### Alternatives

- Unrestricted administrator access
- User impersonation
- Manual database intervention

### Benefits

- Least privilege
- Improved accountability
- Greater transparency
- Limited administrative access
- Clear support session boundaries

### Trade-offs

- Additional authorization complexity
- More extensive security testing
- Additional user approval workflows
- Support session management requirements

The support model will require a separate security and data protection assessment before production use.

---

## Decision Summary

| ADR | Decision | Status |
|---|---|---|
| ADR-001 | Layered Architecture | Implemented |
| ADR-002 | Modular Monolith | Initial implementation |
| ADR-003 | Blazor Interactive Server | Implemented |
| ADR-004 | SQL Server | Implemented |
| ADR-005 | Entity Framework Core | Implemented |
| ADR-006 | ASP.NET Core Identity | Implemented |
| ADR-007 | Shared Database Multi-Tenancy | Existing family operations |
| ADR-008 | User Role Separation | Partially implemented |
| ADR-009 | Real Database Integration Testing | Implemented |
| ADR-010 | Transactional Audit Logging | Initial implementation |
| ADR-011 | Short-lived Database Contexts | Implemented |
| ADR-012 | Separate Deployment Environments | Planned |
| ADR-013 | Progressive Web App | Planned |
| ADR-014 | Controlled Support Access | Planned |

## Maintaining Architectural Decisions

Architectural decisions should be reviewed when:

- Business requirements change
- New security requirements emerge
- Performance limitations are identified
- Infrastructure requirements change
- New technical constraints become relevant

Decisions are not permanent simply because they have been documented.

The architecture should evolve based on actual requirements, measured behavior and informed technical evaluation.

---

This document is maintained as part of the FamilyQuest technical showcase.
