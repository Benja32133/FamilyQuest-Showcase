# Changelog

[Back to project overview](README.md)

This document tracks significant changes and development milestones in FamilyQuest.

The format is inspired by Keep a Changelog, and future releases are intended to follow Semantic Versioning.

FamilyQuest is currently in pre-release development.

## [Unreleased]

### Added

#### Application Architecture

- Established a layered .NET solution.
- Created separate Domain, Application, Infrastructure and Web projects.
- Established dedicated test projects.
- Introduced application service interfaces.
- Configured dependency injection.
- Introduced short-lived database contexts using IDbContextFactory.

#### Database and Persistence

- Configured Microsoft SQL Server.
- Integrated Entity Framework Core.
- Established database migrations.
- Implemented family entities.
- Implemented family membership entities.
- Established the child profile database model.
- Configured entity relationships and database constraints.
- Introduced family-specific membership roles.

#### Authentication and Authorization

- Integrated ASP.NET Core Identity.
- Implemented user registration and login.
- Configured password requirements.
- Configured account lockout settings.
- Introduced platform administrator roles.
- Implemented policy-based authorization.
- Established separate parent and administrator access boundaries.
- Introduced the ICurrentUserService abstraction.
- Implemented server-side family authorization.
- Implemented membership-scoped family queries.
- Added database-level verification of current administrator role membership.

#### Family Management

- Implemented family creation.
- Implemented automatic owner membership creation.
- Implemented family selection.
- Implemented retrieval of authorized families.
- Implemented family-specific dashboard navigation.
- Introduced active child counts in family data projections.

#### User Interface

- Established a reusable visual design system.
- Introduced shared typography and color variables.
- Implemented responsive parent navigation.
- Implemented desktop sidebar navigation.
- Implemented mobile bottom navigation.
- Created the family onboarding experience.
- Created the parent dashboard foundation.
- Introduced reusable dashboard components.
- Introduced reusable loading and empty states.

#### Administration

- Established the platform administrator role.
- Implemented administrator authorization policies.
- Created the initial administrator dashboard.
- Introduced local administrator provisioning.
- Restricted administrator access to standard parent functionality.

#### Audit Logging

- Established a structured audit logging model.
- Introduced audit categories, actions and outcomes.
- Implemented audit event request validation.
- Implemented server-side actor resolution.
- Added audit database configuration and indexes.
- Introduced the IAuditLogService abstraction.
- Implemented transactional audit logging for successful family creation.
- Manually verified successful audit record persistence.

#### Automated Testing

- Established xUnit integration testing.
- Implemented isolated SQL Server test databases.
- Implemented automatic database migration during test initialization.
- Implemented asynchronous test database cleanup.
- Introduced reusable test data seeding.
- Introduced simulated current user services.
- Implemented family authorization integration tests.
- Implemented cross-family access restriction tests.
- Implemented anonymous user restriction tests.
- Implemented administrator restriction tests.
- Implemented tests for outdated administrator role claims.
- Implemented family persistence verification.

#### Technical Documentation

- Created the public FamilyQuest technical showcase.
- Documented the system architecture.
- Documented the database design.
- Documented the security architecture.
- Documented the automated testing strategy.
- Introduced Architectural Decision Records.
- Added selected C# implementation examples.
- Added selected integration test examples.

### Security

- Established family-level logical tenant isolation.
- Restricted access to family-specific resources.
- Separated platform-level and family-level permissions.
- Added server-side authorization checks.
- Introduced structured audit logging.
- Established transactional persistence for family creation and its audit event.
- Added authorization regression test scenarios.

### In Progress

- Extended audit event coverage.
- Denied access event logging.
- Authentication event logging.
- Dedicated audit logging integration tests.
- Audit data retention policies.
- Administrative dashboard development.

### Known Limitations

- Child authentication is not yet implemented.
- Child profile management is not yet complete.
- Mandatory administrator MFA remains outstanding.
- Production email delivery is not configured.
- Audit event coverage remains incomplete.
- Automated audit rollback tests remain outstanding.
- CI/CD pipelines are not yet configured.
- Production deployment infrastructure is not yet established.
- The application has not undergone a production security assessment.

## Planned Release Milestones

The following versions represent proposed development milestones rather than published releases.

| Version | Milestone |
|---|---|
| 0.1.0 | Application Foundation |
| 0.2.0 | Administration and Audit Logging |
| 0.3.0 | Child Management |
| 0.4.0 | Task Management |
| 0.5.0 | Rewards and Gamification |
| 0.6.0 | Subscription and Billing |
| 0.7.0 | Mobile Experience and PWA |
| 0.8.0 | Support and Data Protection |
| 0.9.0 | Beta and Production Readiness |
| 1.0.0 | Official Launch |

## Changelog Maintenance

Future changes will be categorized using:

- Added
- Changed
- Deprecated
- Removed
- Fixed
- Security

Completed release milestones will receive a version number and release date.

Unreleased changes will remain under the Unreleased section until a corresponding release is created.

---

FamilyQuest remains under active development.
