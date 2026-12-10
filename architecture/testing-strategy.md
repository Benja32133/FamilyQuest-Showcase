# Testing Strategy

[Back to project overview](../README.md)

## 1. Overview

FamilyQuest is developed with an emphasis on automated testing, data integrity and verification of authorization boundaries.

Testing is introduced incrementally alongside application functionality rather than being postponed until the end of development.

The current testing strategy focuses primarily on database integration and application-level security.

## 2. Testing technologies

| Technology | Responsibility |
|---|---|
| xUnit | Automated test framework |
| Microsoft.NET.Test.Sdk | Test execution infrastructure |
| SQL Server | Relational integration testing |
| Entity Framework Core | Database persistence and migrations |
| Coverlet | Code coverage tooling |
| Visual Studio Test Explorer | Local test execution |

## 3. Test project structure

```text
FamilyQuest/
├── FamilyQuest.Domain.Tests
└── FamilyQuest.IntegrationTests
    ├── Infrastructure
    ├── Security
    └── Services
```

### Domain.Tests

A dedicated project for domain-level testing.

Its role will expand as additional business rules and domain functionality are introduced.

### IntegrationTests

Contains tests that verify interactions between application services, authorization logic and SQL Server persistence.

## 4. Testing approach

FamilyQuest distinguishes between different levels of testing.

| Test type | Purpose | Status |
|---|---|---|
| Unit tests | Verify isolated business rules | Foundation established |
| Integration tests | Verify service and database interactions | Implemented |
| Authorization tests | Verify application-level access boundaries | Implemented |
| End-to-end tests | Verify complete user workflows | Planned |
| Performance tests | Evaluate behavior under load | Planned |
| Production security tests | Assess deployment security | Planned |

The current test suite does not represent complete coverage of the application.

## 5. Real database integration testing

Integration tests use SQL Server rather than relying exclusively on an in-memory database provider.

This allows tests to interact with the actual relational database engine used by the application.

Potential benefits include verification of:

- Database migrations
- Foreign key relationships
- Unique constraints
- Relational query behavior
- Database persistence
- Transactional behavior

Using a real database introduces additional execution time and infrastructure requirements.

This trade-off is accepted for integration tests where relational database behavior is important.

## 6. Isolated test databases

Each integration test creates an independent SQL Server test database with a unique name.

This prevents tests from sharing application data and reduces dependencies between test scenarios.

```mermaid
flowchart TD
    A["Start integration test"]
    B["Create isolated test database"]
    C["Apply EF Core migrations"]
    D["Seed required test data"]
    E["Execute application service"]
    F["Assert expected behavior"]
    G["Dispose test database"]

    A --> B
    B --> C
    C --> D
    D --> E
    E --> F
    F --> G
```

Test databases are removed through asynchronous disposal.

The cleanup implementation validates the expected database name before deleting it.

The integration tests are intended to run against dedicated development or testing infrastructure, never production databases.

## 7. Test infrastructure

Reusable test infrastructure reduces duplication and makes test scenarios easier to maintain.

### TestDatabase

Responsible for:

- Creating isolated database configurations
- Generating unique database names
- Applying EF Core migrations
- Creating database contexts
- Cleaning up test databases

### TestDbContextFactory

Provides database contexts through the same abstraction used by application services.

This allows the actual service implementations to operate against isolated test databases.

### TestDataSeeder

Creates controlled test data for individual scenarios.

Supported test data includes:

- Standard user accounts
- Platform administrator accounts
- Families
- Family memberships
- Family-specific roles

Test data is fictional and independent of real customer information.

### TestCurrentUserService

Provides a controllable implementation of ICurrentUserService.

It allows tests to simulate:

- Authenticated users
- Anonymous users
- Platform administrators
- Different user identities

Authentication state is simulated, while application service logic and database interactions remain real.

## 8. Test design

Tests generally follow the Arrange, Act, Assert pattern.

### Arrange

Prepare an isolated database, create the required test data and configure the current user.

### Act

Execute the application operation being tested.

### Assert

Verify that the operation returns the expected result and preserves the required authorization boundaries.

Where relevant, database state is inspected to verify persistence behavior.

## 9. Authorization testing

Authorization testing is particularly important because FamilyQuest uses a shared database with family-level logical tenant isolation.

Existing test scenarios include:

| Scenario | Expected behavior |
|---|---|
| Family owner requests own family | Access granted |
| Authorized parent requests shared family | Access granted |
| User requests an unrelated family | No family data returned |
| User lists families | Only authorized families returned |
| Anonymous user requests protected functionality | Access denied |
| Platform administrator requests parent functionality | Access denied |
| Administrator is also a family member | Parent functionality remains restricted |
| User receives administrator role after authentication | Current database role is respected |
| Authenticated user no longer exists | Access denied |
| Membership contains an unsupported role | Family access denied |

These tests verify the existing family service rather than the complete browser authentication pipeline.

## 10. Example security scenario

The following diagram illustrates the cross-family authorization scenario.

```mermaid
sequenceDiagram
    participant Test
    participant Service as FamilyService
    participant DB as SQL Server

    Test->>DB: Create two users and separate families
    Test->>Test: Configure current user
    Test->>Service: Request unrelated family
    Service->>DB: Validate current user
    Service->>DB: Query authorized membership
    DB-->>Service: No matching membership
    Service-->>Test: No family returned
    Test->>Test: Assert access restriction
```

The objective is to verify that knowledge of a resource identifier does not grant access to another family's information.

## 11. Persistence testing

Existing persistence tests verify selected database operations, including:

- Database initialization
- Migration execution
- User creation
- Family creation
- Owner membership creation
- Family membership relationships
- Platform role assignment

Additional tests will be introduced as new entities and business operations are implemented.

## 12. Audit logging tests

FamilyQuest includes a transactional audit logging foundation.

Successful family creation and its corresponding audit record are persisted through the same SaveChangesAsync operation.

Successful audit record persistence has been manually verified.

Dedicated automated audit logging tests are planned to cover:

- Correct event category
- Correct action identifier
- Correct event outcome
- Correct actor attribution
- Correct resource references
- Transactional consistency
- Rollback behavior
- Denied access events
- Invalid audit requests

These scenarios are not yet represented as completed automated test coverage.

## 13. Test isolation and safety

The testing infrastructure is designed to avoid interaction with the normal application database.

Important principles include:

- Unique test database names
- Controlled test data
- Independent test scenarios
- Explicit database cleanup
- Validation before database deletion
- No real customer information

Additional environment-level safeguards will be introduced before automated testing is integrated into deployment pipelines.

## 14. Continuous integration

Automated CI/CD pipelines are planned.

The intended pipeline will include:

```mermaid
flowchart LR
    A["Code change"]
    B["Restore dependencies"]
    C["Build solution"]
    D["Run automated tests"]
    E{"Tests passed?"}
    F["Deployment candidate"]
    G["Stop pipeline"]

    A --> B
    B --> C
    C --> D
    D --> E
    E -->|Yes| F
    E -->|No| G
```

The goal is to prevent known failing builds from progressing to deployment.

Continuous integration is not yet configured as part of the current application infrastructure.

## 15. Future test coverage

As FamilyQuest evolves, automated testing will expand to include:

- Child profile management
- Restricted child authentication
- Task creation and completion
- Task approval workflows
- Virtual currency transactions
- Reward redemption
- Duplicate transaction prevention
- Concurrent operations
- Subscription management
- Payment webhook processing
- Support access authorization
- Session expiration and revocation
- Data retention and deletion workflows

## 16. Known limitations

The current testing strategy has several limitations:

- Integration tests require SQL Server.
- Authentication state is simulated in service-level tests.
- Browser-level authentication is not fully covered.
- Concurrency testing is not yet established.
- Production load testing has not been conducted.
- Automated audit rollback tests remain outstanding.
- CI/CD integration is planned.
- No verified code coverage percentage is currently published.

These limitations will be addressed incrementally as the application develops.

## 17. Testing philosophy

Testing is treated as part of the development process rather than a separate final activity.

New functionality should introduce tests for relevant business rules, authorization boundaries and persistence behavior.

The objective is not simply to maximize the number of tests, but to verify behavior that matters to application correctness, security and maintainability.

---

This document describes the current testing foundation and planned testing improvements of FamilyQuest.
