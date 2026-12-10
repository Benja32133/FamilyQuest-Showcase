# Database Design

[Back to project overview](../README.md)

## 1. Overview

FamilyQuest uses Microsoft SQL Server as its relational database, with Entity Framework Core responsible for persistence, entity mapping and database migrations.

The database is designed with an emphasis on:

- Data integrity
- Family-level data isolation
- Referential integrity
- Maintainability
- Transactional consistency
- Data minimization
- Future extensibility

## 2. Technology

| Technology | Responsibility |
|---|---|
| Microsoft SQL Server | Relational database engine |
| Entity Framework Core | Object-relational mapping |
| EF Core Migrations | Database schema versioning |
| Fluent API | Entity and relationship configuration |
| ASP.NET Core Identity | User and authentication persistence |
| LINQ | Application-level database queries |

## 3. Entity Relationship Diagram

The following diagram represents the current core database model.

```mermaid
erDiagram
    AspNetUsers ||--o{ FamilyMembers : membership
    Families ||--o{ FamilyMembers : contains
    Families ||--o{ Children : contains

    AspNetUsers {
        string Id PK
        string UserName
        string Email
        string PasswordHash
        string SecurityStamp
    }

    Families {
        guid Id PK
        string Name
        datetime CreatedAtUtc
    }

    FamilyMembers {
        guid Id PK
        guid FamilyId FK
        string UserId FK
        int Role
        datetime JoinedAtUtc
    }

    Children {
        guid Id PK
        guid FamilyId FK
        string FirstName
        string AvatarKey
        string PinHash
        bool IsActive
        datetime CreatedAtUtc
    }

    AuditLogs {
        guid Id PK
        datetime OccurredAtUtc
        string ActorUserId
        int ActorType
        guid ActorChildId
        int Category
        string Action
        int Outcome
        guid FamilyId
        string TargetType
        string TargetId
        string ReasonCode
        string CorrelationId
        guid SupportSessionId
    }
```

The diagram is simplified and excludes additional tables managed by ASP.NET Core Identity.

AuditLogs intentionally does not enforce foreign key relationships to the referenced business entities.

## 4. Core entities

### Families

Represents the central organizational unit within FamilyQuest.

A family acts as a logical tenant and provides the boundary for family-specific data.

| Property | Type | Description |
|---|---|---|
| Id | GUID | Primary key |
| Name | String | Family name |
| CreatedAtUtc | DateTime | Creation timestamp |

### FamilyMembers

Represents the relationship between an authenticated user and a family.

This entity enables a many-to-many relationship between users and families.

| Property | Type | Description |
|---|---|---|
| Id | GUID | Primary key |
| FamilyId | GUID | Reference to family |
| UserId | String | Reference to Identity user |
| Role | Enum | Family-specific permission level |
| JoinedAtUtc | DateTime | Membership timestamp |

Supported family roles:

- Owner
- Parent

Family-specific roles are separated from platform-level administrative roles.

### Children

Represents a child profile belonging to a family.

| Property | Type | Description |
|---|---|---|
| Id | GUID | Primary key |
| FamilyId | GUID | Reference to family |
| FirstName | String | First name or nickname |
| AvatarKey | String | Optional avatar reference |
| PinHash | String | Optional hashed PIN |
| IsActive | Boolean | Profile activation status |
| CreatedAtUtc | DateTime | Creation timestamp |

Child profiles are separated from standard ASP.NET Core Identity accounts.

The database entity is implemented, while child profile management and restricted authentication are planned.

The presence of the PinHash field does not mean that PIN authentication has already been implemented.

### AuditLogs

Represents structured records of important application events.

The audit logging model supports:

- Actor identification
- Event categorization
- Action tracking
- Event outcomes
- Resource references
- UTC timestamps
- Correlation identifiers
- Reason codes
- Future support session references

Audit records are independent of business entity lifecycles.

This prevents automatic removal of audit records through cascading business entity deletions.

Audit data may still contain personal information and requires an explicit retention and deletion policy.

## 5. Database constraints

Database constraints provide an additional layer of protection beyond application-level validation.

Current constraints include:

| Entity | Constraint |
|---|---|
| Families | Primary key and required family name |
| FamilyMembers | Primary key and foreign keys |
| FamilyMembers | Unique combination of FamilyId and UserId |
| Children | Primary key and family foreign key |
| Children | Required first name |
| AuditLogs | Required action and valid enum values |

The unique membership constraint prevents duplicate memberships for the same user and family.

## 6. Referential integrity

Relationships are explicitly configured using Entity Framework Core Fluent API.

Current deletion behavior:

| Relationship | Behavior |
|---|---|
| Family to FamilyMembers | Cascade |
| Family to Children | Cascade |
| Identity user to FamilyMembers | Restrict |
| Business entities to AuditLogs | No enforced foreign key |

Restricting user deletion while memberships exist helps prevent invalid references.

Complete account deletion and family deletion workflows will be implemented separately.

## 7. Multi-tenancy

FamilyQuest uses a shared database with logical tenant isolation.

Each family represents a tenant.

Family-specific entities are associated with a FamilyId.

```mermaid
flowchart TD
    DB[("Shared SQL Server Database")]

    DB --> A["Family A"]
    DB --> B["Family B"]
    DB --> C["Family C"]

    A --> AM["Family Members"]
    A --> AC["Child Profiles"]

    B --> BM["Family Members"]
    B --> BC["Child Profiles"]

    C --> CM["Family Members"]
    C --> CC["Child Profiles"]
```

Tenant isolation is enforced through application-level authorization and scoped database queries.

The existing family service validates membership before returning family-specific information.

Future services must apply the same authorization principles.

Database foreign keys alone do not provide tenant authorization.

## 8. Transactional consistency

Related database changes are persisted together when they represent a single business operation.

An existing example is family creation.

The operation persists:

1. The family entity
2. The owner membership
3. The corresponding audit record

```mermaid
flowchart TD
    A["Create family request"]
    B["Validate authorization"]
    C["Prepare family"]
    D["Prepare owner membership"]
    E["Prepare audit entry"]
    F["SaveChangesAsync"]
    G["Transaction committed"]
    H["Transaction rolled back"]

    A --> B
    B --> C
    C --> D
    D --> E
    E --> F
    F -->|Success| G
    F -->|Database operation fails| H
```

The entities are persisted through the same database context and SaveChangesAsync operation.

This provides transactional consistency through EF Core's relational transaction behavior.

Successful persistence has been manually verified.

Dedicated audit logging rollback tests are planned.

## 9. Database indexing

Indexes are used to support efficient database queries.

The audit logging model includes indexes for:

- OccurredAtUtc
- FamilyId and OccurredAtUtc
- ActorUserId and OccurredAtUtc
- Category and OccurredAtUtc
- SupportSessionId and OccurredAtUtc
- CorrelationId

Indexing decisions will be reviewed as the database grows and actual query patterns become available.

No production performance benchmarks have been conducted yet.

## 10. Entity configuration

Database mappings are maintained in dedicated entity configuration classes.

The DbContext automatically applies configurations from the Infrastructure assembly.

This separates persistence configuration from domain entities and keeps the database model easier to maintain.

## 11. Database migrations

Entity Framework Core migrations are used to manage database schema changes.

Migrations are maintained as part of the application source code and version-controlled through Git.

This enables database changes to be reviewed, reproduced and tested across environments.

## 12. Database testing

Integration tests use isolated SQL Server databases.

Each test database is created with a unique name, initialized through EF Core migrations and removed after testing.

This approach enables verification of:

- Database migrations
- Entity persistence
- Family membership relationships
- Authorization boundaries
- Family data isolation

The test suite will expand as additional business functionality is introduced.

## 13. Data protection

FamilyQuest aims to minimize the amount of personal information stored.

The current child entity is designed around limited profile information rather than extensive personal details.

Planned data protection measures include:

- Defined data retention policies
- Account deletion workflows
- Personal data export
- Secure child authentication
- Controlled administrative access
- Audit log retention
- Environment isolation
- Backup and recovery procedures

These measures are not yet fully implemented.

## 14. Future database extensions

The database model will evolve as additional functionality is developed.

Planned business areas include:

- Tasks and recurring tasks
- Task completion and approval
- Virtual currency transactions
- Experience points
- Rewards and redemptions
- Child sessions and devices
- Support access requests
- Support sessions
- Family subscriptions
- Payment integration

Future entities will be introduced incrementally alongside their corresponding business logic, authorization rules and automated tests.

---

This document describes the current database foundation and planned architectural extensions of FamilyQuest.
