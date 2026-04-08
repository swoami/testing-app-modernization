<!--
Sync Impact Report
==================
Version change: 0.0.0 → 1.0.0
Modified principles: N/A (initial creation)
Added sections: All (initial constitution)
  - Migration Mode
  - Core Principles (6 principles)
  - Current Technology Stack
  - Architecture Constraints
  - Development Workflow
  - Governance
Removed sections: None
Templates requiring updates:
  - plan-template.md: ✅ reviewed (compatible)
  - spec-template.md: ✅ reviewed (compatible)
  - tasks-template.md: ✅ reviewed (compatible)
Follow-up TODOs: None
-->

# eShopLite Constitution

## Migration Mode

**Mode**: UPGRADE

**Justification**: The eShopLite application is a functioning ASP.NET Core MVC application on .NET 9.0 with established patterns (Controllers, Services, EF Core). An in-place upgrade preserves the existing codebase, git history, and operational knowledge while incrementally refactoring toward a more scalable, decomposed architecture. The codebase is small enough that incremental migration is practical and lower-risk than a full rewrite.

## Core Principles

### I. Incremental Migration

All modernization MUST proceed in small, independently verifiable steps. Each step MUST leave the application in a working state. No "big bang" refactors — every change MUST be deployable and testable in isolation. Rollback to the previous working state MUST always be possible. Feature flags or adapter patterns SHOULD be used to enable gradual cutover.

**Rationale**: The monolithic eShopLite application serves as a running system. Breaking changes during migration introduce risk. Incremental steps ensure continuous delivery and reduce integration failures.

### II. Domain-Driven Decomposition

Bounded contexts MUST be identified before any service extraction. The current domains — **Product Catalog** and **Store Locations** — represent the primary decomposition candidates. Each domain MUST own its data and expose behavior through well-defined interfaces. Cross-domain communication MUST use explicit contracts (DTOs, events, or API calls), never shared database access. Service boundaries MUST align with business capabilities, not technical layers.

**Rationale**: The current monolith mixes Product and Store concerns in a single controller and shared DbContext. Clean domain boundaries enable independent scaling, deployment, and team ownership.

### III. API-First Design

All inter-service and client-facing communication MUST be defined by explicit API contracts before implementation. Contracts MUST be versioned. Internal service interfaces (e.g., `IStoreService`) MUST be preserved as abstractions even as implementations evolve behind them. New endpoints MUST follow RESTful conventions with proper HTTP semantics and status codes.

**Rationale**: The existing code already uses `IStoreService` abstraction, demonstrating good interface-driven design. Extending this pattern to API boundaries ensures smooth transition from in-process calls to network calls during decomposition.

### IV. Modern .NET Patterns

Code MUST use current .NET 9.0 idioms and framework features:
- `System.Text.Json` MUST replace `Newtonsoft.Json` for serialization.
- Nullable reference types MUST be enforced (already enabled in project).
- Minimal API patterns SHOULD be considered for new lightweight endpoints.
- EF Core best practices MUST be followed: async operations, proper migrations, no in-memory database in production.
- Dependency injection MUST remain the primary composition mechanism.
- `ViewBag` usage SHOULD be replaced with strongly-typed view models.

**Rationale**: The codebase uses `Newtonsoft.Json` attributes and `ViewBag` — patterns from older ASP.NET. Adopting modern .NET patterns reduces dependencies, improves performance, and aligns with the ecosystem direction.

### V. Testability & Quality

Every service and domain component MUST be independently testable. The existing interface-based design (`IStoreService`, `IStoreDbContext`) MUST be preserved and extended to new components. Unit tests MUST cover business logic. Integration tests MUST verify data access and API contracts. Seed data MUST be separated from the DbContext into dedicated configuration or migration scripts. Code MUST compile without warnings.

**Rationale**: The current codebase has testable interfaces but no test projects. Establishing test coverage before refactoring ensures that modernization does not introduce regressions.

### VI. Cloud-Native Readiness

The application MUST be prepared for containerized deployment. Configuration MUST be externalized (environment variables, configuration providers) — no hardcoded values. Health check endpoints MUST be added. Logging MUST use structured logging via `ILogger<T>`. The in-memory database MUST be replaceable with a persistent store (SQL Server, PostgreSQL) via configuration alone. The YARP reverse proxy configuration MUST support service discovery patterns.

**Rationale**: The current `ProxyTo` configuration and in-memory database are development conveniences. Production readiness requires externalized configuration, persistent storage, and operational observability.

## Current Technology Stack

| Component | Current Version | Notes |
|-----------|----------------|-------|
| .NET | 9.0 | Target framework `net9.0` |
| ASP.NET Core MVC | 9.0 | Controllers + Razor Views |
| Entity Framework Core | 9.0.0 | In-Memory provider |
| Newtonsoft.Json | 13.0.3 | Used for model serialization attributes |
| YARP Reverse Proxy | 2.0.1 | Forward proxy to backend services |
| SystemWebAdapters | 1.3.0 | Legacy ASP.NET compatibility layer |
| Bootstrap | 5.x | CSS framework (bundled) |
| jQuery | 3.7.1 | Client-side scripting (bundled) |

## Architecture Constraints

- **Single Solution**: All modernization MUST remain within a single solution (`eShopLite.sln`) until explicit service extraction is planned and approved.
- **Namespace Consistency**: The mixed namespace pattern (`eShopLite.StoreCore` vs `eShopLite.StoreFx`) MUST be unified under a consistent naming scheme before decomposition.
- **Backward Compatibility**: Existing URL routes (`/`, `/Home/Products`, `/Home/Stores`) MUST continue to function throughout migration.
- **Data Seeding**: The current seed data in `StoreDbContext.OnModelCreating` MUST be extracted into a separate seeding mechanism before production database migration.
- **No Premature Optimization**: Service extraction MUST NOT proceed until domain boundaries are validated through interface segregation within the monolith.

## Development Workflow

- **Branch Strategy**: Feature branches MUST be used for each modernization unit. Branch naming follows `{number}-{short-name}` convention.
- **Review Gates**: All changes MUST pass build verification before merge. Test coverage MUST not decrease.
- **Documentation**: Each modernization step MUST be documented in the corresponding spec and plan files under `.github/modernize/`.
- **Commit Hygiene**: Commits MUST be atomic — one logical change per commit with descriptive messages following conventional commit format.

## Governance

This constitution is the authoritative document governing the eShopLite modernization effort. All implementation plans, specifications, and task lists MUST comply with the principles defined herein.

- **Amendment Process**: Any change to this constitution MUST be documented with rationale, reviewed, and versioned according to semantic versioning (MAJOR.MINOR.PATCH).
- **Compliance Verification**: Every PR and code review MUST verify alignment with these principles. Deviations MUST be explicitly justified and documented.
- **Conflict Resolution**: When implementation guidance conflicts with this constitution, the constitution takes precedence.
- **Review Cadence**: This constitution SHOULD be reviewed after each major modernization milestone.

**Version**: 1.0.0 | **Ratified**: 2026-04-08 | **Last Amended**: 2026-04-08
