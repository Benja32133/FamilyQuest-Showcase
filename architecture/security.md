# Security Architecture

[Back to project overview](../README.md)

## 1. Overview

Security is a fundamental architectural consideration in FamilyQuest.

As a multi-tenant family management platform intended to handle information about both parents and children, the application requires clearly defined authorization boundaries and controlled access to personal information.

The security architecture is designed around the following principles:

- Least privilege
- Separation of responsibilities
- Server-side authorization
- Tenant isolation
- Defense in depth
- Data minimization
- Accountability
- Secure defaults

The application is currently under development and has not undergone a production security assessment.

## 2. Authentication

FamilyQuest uses ASP.NET Core Identity as its authentication foundation for standard user accounts.

The current implementation includes:

- Identity-based user accounts
- Password hashing through ASP.NET Core Identity
- Cookie-based authentication
- Password complexity requirements
- Account lockout configuration
- Unique email requirements
- Authentication state management
- Environment-specific account confirmation requirements

Production email delivery and mandatory administrator multi-factor authentication remain outstanding.

## 3. User types

FamilyQuest is designed around three primary user types.

| User type | Responsibility | Status |
|---|---|---|
| Platform Administrator | Platform administration | Foundation implemented |
| Parent | Management of authorized families | Implemented |
| Child | Restricted child experience | Planned |

These user types have different responsibilities and authorization requirements.

Child authentication will be implemented separately from standard parent authentication.

## 4. Platform roles and family roles

FamilyQuest distinguishes between platform-level roles and family-specific roles.

### Platform role

PlatformAdmin is a global ASP.NET Core Identity role.

It provides access to the platform administration area through a dedicated authorization policy.

It does not automatically grant access to the parent area.

### Family roles

Family-specific roles are represented through the FamilyMember entity.

The current roles are:

- Owner
- Parent

These roles are associated with an individual family rather than the entire platform.

A user can therefore belong to multiple families without receiving unrestricted access to other families.

## 5. Policy-based authorization

ASP.NET Core authorization policies are used to separate application areas.

| Policy | Purpose | Status |
|---|---|---|
| AccessAdminArea | Restrict platform administration | Implemented |
| AccessParentArea | Restrict parent functionality | Implemented |
| AccessChildArea | Restrict child functionality | Planned |

The parent authorization policy excludes platform administrators.

Authorization is not limited to navigation visibility or user interface components.

Sensitive application operations also perform server-side authorization checks.

## 6. Current user abstraction

The application defines an ICurrentUserService interface.

This abstraction provides access to the current authentication and authorization state without requiring infrastructure services to depend directly on Blazor components.

The current implementation integrates with:

- AuthenticationStateProvider
- Claims-based identity
- ASP.NET Core authorization services

The abstraction also allows authentication scenarios to be simulated during integration testing.

## 7. Tenant isolation

FamilyQuest uses a shared relational database with family-level logical isolation.

Each family represents a tenant.

Access to family-specific information requires an authorized family membership.

The existing family service applies authorization checks and membership-scoped queries before returning family information.

```mermaid
flowchart TD
    A["Family resource request"]
    B{"Authenticated and authorized parent?"}
    C{"Valid family membership?"}
    D["Return authorized resource"]
    E["Deny access"]

    A --> B
    B -->|Yes| C
    B -->|No| E
    C -->|Yes| D
    C -->|No| E
```

Knowing a family identifier is not sufficient to access that family's information.

Future services must enforce the same authorization boundaries.

Tenant isolation is currently implemented at the application level rather than through SQL Server row-level security.

## 8. Defense in depth

Security checks are applied at multiple levels.

| Layer | Responsibility |
|---|---|
| Authentication | Establish user identity |
| Authorization policies | Restrict application areas |
| Application services | Validate access to operations |
| Database queries | Restrict family-specific resources |
| Database constraints | Protect structural data integrity |
| Audit logging | Record selected application events |
| Automated tests | Verify security behavior |

The family service additionally verifies that the authenticated user exists and checks current administrator role membership in the database.

This provides protection against selected scenarios involving outdated authentication claims.

## 9. Resource access behavior

Family-specific resources are retrieved through membership-scoped database queries.

For the existing family retrieval operation, inaccessible and nonexistent family resources both produce an empty result.

This reduces unnecessary disclosure about whether a particular family exists.

Authorization decisions must not depend solely on identifiers supplied by the client.

## 10. Audit logging

FamilyQuest includes a structured audit logging foundation.

Audit records can represent:

- Actor identity
- Actor type
- Event category
- Action
- Outcome
- UTC timestamp
- Resource references
- Reason codes
- Correlation identifiers

Audit logging is intended to support accountability, investigation and operational traceability.

### Transactional audit logging

Successful family creation and its corresponding audit record are persisted through the same database context and SaveChangesAsync operation.

This is designed to prevent inconsistent persistence between the business operation and its audit record.

Successful persistence has been manually verified.

Dedicated rollback tests are planned.

### Current limitations

Audit logging coverage is still being expanded.

Outstanding work includes:

- Denied access events
- Authentication events
- Administrative events
- Audit retention policies
- Audit access restrictions
- Protection against excessive event generation
- Database-level restrictions on audit modification

The current audit implementation is not claimed to be tamper-proof.

## 11. Automated security testing

FamilyQuest uses xUnit and isolated SQL Server test databases to verify application-level authorization behavior.

Existing test scenarios include:

- Authorized family owner access
- Authorized parent access
- Cross-family access restrictions
- Anonymous user restrictions
- Administrator restrictions
- Invalid family membership roles
- Missing user accounts
- Changes to administrator roles after authentication

These tests validate the existing family service and its database interactions.

The current tests do not replace browser-level security testing, penetration testing or a production security review.

## 12. Planned child authentication

Child profiles are represented separately from standard Identity user accounts.

The planned authentication model will include:

- Restricted child sessions
- Secure PIN verification
- Limited access to child-specific functionality
- Session expiration and revocation
- Rate limiting
- Parent-controlled device authorization

Child sessions must not inherit parent or platform administrator privileges.

Switching between parent and child experiences must preserve the authorization boundary.

This functionality is not yet implemented.

## 13. Planned administrative support access

Platform administrators are not intended to receive unrestricted access to private family information.

A dedicated support access model is planned.

The intended workflow includes:

- A documented support access request
- Explicit family owner approval
- Limited access scope
- Time-limited authorization
- Read-only access by default
- Revocation capabilities
- Audit logging

Administrators will retain their own identity during support sessions rather than impersonating family members.

Support authorization will be validated independently of standard parent authorization.

This feature is planned and is not yet available.

## 14. Data protection

FamilyQuest aims to minimize the collection and storage of personal information.

The planned child experience is designed without requiring a standard email-based account for each child.

Additional data protection measures are planned, including:

- Personal data export
- Account and family deletion workflows
- Defined retention periods
- Audit data retention
- Secure backup procedures
- Restricted administrative access
- Privacy information for parents and children

Data protection is an ongoing architectural and operational responsibility.

The current application is not claimed to be GDPR compliant.

## 15. Environment security

Separate deployment environments are planned for:

- Development
- Staging
- Production
- Public demonstration

Each environment should use independent configuration, credentials and databases.

Public demonstration environments must use fictional data and must not have access to production resources.

Application secrets must not be stored in public source repositories.

## 16. Security roadmap

### Implemented foundations

- [x] ASP.NET Core Identity
- [x] Policy-based authorization
- [x] Platform and family role separation
- [x] Family-level authorization
- [x] Server-side permission checks
- [x] Membership-scoped database queries
- [x] Automated authorization integration tests
- [x] Structured audit logging foundation
- [x] Transactional audit logging for family creation

### Outstanding security work

- [ ] Extended audit event coverage
- [ ] Audit logging integration tests
- [ ] Audit retention and access controls
- [ ] Mandatory administrator MFA
- [ ] Production email delivery
- [ ] Restricted child authentication
- [ ] Child session management
- [ ] Controlled support access
- [ ] Production secret management
- [ ] Environment isolation
- [ ] Application-level rate limiting
- [ ] Security monitoring
- [ ] Account deletion and data export
- [ ] Browser-level security testing
- [ ] Production security assessment

## 17. Security philosophy

Security is treated as an ongoing development responsibility rather than a completed feature.

New functionality must introduce appropriate authorization rules, data access restrictions and automated tests.

The goal is to establish a maintainable security foundation that evolves alongside the product.

---

This document describes the current security architecture and planned security improvements of FamilyQuest.
