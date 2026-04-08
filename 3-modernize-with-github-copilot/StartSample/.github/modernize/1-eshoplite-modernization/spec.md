# Feature Specification: eShopLite Modernization

> Governed by: `.github/modernize/constitution.md`

**Feature Branch**: `1-eshoplite-modernization`
**Created**: 2026-04-08
**Status**: Draft
**Input**: Modernize eShopLite ASP.NET Core MVC monolith — improve architecture, identify microservices boundaries, upgrade code quality

## Scope Baseline *(mandatory)*

- **Discovery method**: Solution analysis of `eShopLite.sln` and all source files under `src/eShopLite.StoreCore/`
- **Total items discovered**: 12 source artifacts (1 project, 1 controller, 1 service, 2 interfaces, 2 models, 1 DbContext, 1 Program.cs, 3 views)
- **Items in scope**: 12 (all artifacts are candidates for modernization)

---

## User Scenarios & Testing *(mandatory)*

### User Story 1 — Domain Separation within Monolith (Priority: P1)

Refactor the monolith to establish clean domain boundaries between Product Catalog and Store Locations while keeping the application as a single deployable unit. This is the foundational step for all subsequent modernization.

**Why this priority**: Without clean domain boundaries, no further decomposition or code quality improvements are safe. This is the prerequisite for microservices readiness.

**Independent Test**: After this story, Products and Stores features use separate controllers, separate services, and separate interfaces — but the app still runs identically. All existing URLs continue to work.

**Acceptance Scenarios**:

1. **Given** the application is running, **When** a user navigates to `/Home/Products`, **Then** the ProductsController renders the Products view with the full product catalog (9 items)
2. **Given** the application is running, **When** a user navigates to `/Home/Stores`, **Then** the StoresController renders the Stores view with all store locations (9 items)
3. **Given** the application source code, **When** inspecting `IProductService`, **Then** it defines only product-related operations (`GetProducts`)
4. **Given** the application source code, **When** inspecting `IStoreLocationService`, **Then** it defines only store-related operations (`GetStores`)
5. **Given** the legacy `/Home/Products` URL, **When** a user requests it, **Then** the route resolves correctly (backward compatibility maintained)

---

### User Story 2 — Dependency Modernization (Priority: P2)

Replace legacy dependencies with modern .NET equivalents: `Newtonsoft.Json` → `System.Text.Json`, evaluate and remove `SystemWebAdapters` if unnecessary, and add async data access patterns.

**Why this priority**: Reduces external dependency surface, improves performance, and aligns with .NET 9.0 ecosystem standards. This is low-risk and high-value.

**Independent Test**: After this story, the application compiles without `Newtonsoft.Json` package reference, models use `[JsonPropertyName]` attributes, and data access methods are async. Functional behavior is identical.

**Acceptance Scenarios**:

1. **Given** the `Product` model, **When** serialized to JSON, **Then** property names match the original camelCase convention (`id`, `name`, `description`, `price`, `imageUrl`)
2. **Given** the `StoreInfo` model, **When** serialized, **Then** output matches original format
3. **Given** `StoreService.GetProducts()`, **When** invoked, **Then** it returns products asynchronously via `Task<IEnumerable<Product>>`
4. **Given** the `.csproj` file, **When** inspected, **Then** `Newtonsoft.Json` package reference is absent

---

### User Story 3 — Code Quality & Structure (Priority: P3)

Unify namespaces, extract seed data, replace ViewBag with strongly-typed view models, add structured logging, and add health check endpoints.

**Why this priority**: Improves maintainability, developer experience, and operational readiness. Builds on the clean domain structure from US1.

**Independent Test**: After this story, all namespaces follow `eShopLite.StoreCore.*` pattern, seed data is in separate configuration classes, views use view models, and `/health` endpoint returns 200 OK.

**Acceptance Scenarios**:

1. **Given** any source file, **When** inspecting the namespace, **Then** it follows `eShopLite.StoreCore.{Layer}` pattern (no `StoreFx` references)
2. **Given** `StoreDbContext.OnModelCreating`, **When** inspected, **Then** it does NOT contain inline seed data
3. **Given** the Products view, **When** rendered, **Then** it uses a `ProductsViewModel` with a `Message` property (no ViewBag)
4. **Given** the running application, **When** `GET /health` is called, **Then** it returns HTTP 200

---

### User Story 4 — Test Foundation (Priority: P4)

Add an xUnit test project with unit tests for services and integration tests for controller actions covering the core Product and Store scenarios.

**Why this priority**: Tests provide a safety net for ongoing modernization. Establishing coverage after structural cleanup (US1-US3) ensures tests cover the target architecture, not legacy code.

**Independent Test**: The test project builds, all tests pass, and coverage reports show >80% of service methods tested.

**Acceptance Scenarios**:

1. **Given** the solution, **When** `dotnet test` is executed, **Then** all tests pass with exit code 0
2. **Given** `ProductService`, **When** tested with a mock `DbContext`, **Then** `GetProductsAsync()` returns expected results
3. **Given** `StoresController`, **When** tested with a mock service, **Then** the `Stores` action returns a `ViewResult` with the correct model

---

### Edge Cases

- What happens when the database has no seed data? Services MUST return empty collections, not null or throw.
- How does the app behave if `ProxyTo` is empty? YARP forwarding MUST be skipped gracefully (current behavior is correct).
- What if a namespace migration breaks Razor view `@using` directives? All views MUST be updated atomically with model namespace changes.

## Requirements *(mandatory)*

### Functional Requirements

- **REQ-001**: System MUST separate Product Catalog and Store Locations into distinct controller/service pairs
- **REQ-002**: System MUST maintain backward compatibility for all existing URL routes
- **REQ-003**: System MUST replace `Newtonsoft.Json` with `System.Text.Json` while preserving JSON serialization format
- **REQ-004**: System MUST convert synchronous data access to async/await pattern
- **REQ-005**: System MUST unify all namespaces under `eShopLite.StoreCore.*`
- **REQ-006**: System MUST extract seed data from `StoreDbContext.OnModelCreating` into dedicated configuration
- **REQ-007**: System MUST replace `ViewBag` usage with strongly-typed view models
- **REQ-008**: System MUST expose a `/health` endpoint returning HTTP 200 when the application is healthy
- **REQ-009**: System MUST add structured logging via `ILogger<T>` in controllers and services
- **REQ-010**: System MUST include an xUnit test project with unit tests for service and controller layers
- **REQ-011**: System MUST evaluate `SystemWebAdapters` dependency and remove if no longer needed
- **REQ-012**: System MUST keep the solution as a single deployable unit (no service extraction in this phase)

### Key Entities

- **Product**: Outdoor equipment item with Id, Name, Description, Price, ImageUrl. Belongs to Product Catalog domain.
- **StoreInfo**: Physical retail location with Id, Name, City, State, Hours. Belongs to Store Locations domain.
- **ProductsViewModel**: Strongly-typed view model wrapping product collection and display metadata.
- **StoresViewModel**: Strongly-typed view model wrapping store collection and display metadata.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Application builds with zero warnings and zero errors after all changes
- **SC-002**: All existing routes (`/`, `/Home/Products`, `/Home/Stores`) return correct content
- **SC-003**: `Newtonsoft.Json` package reference is removed from `.csproj`
- **SC-004**: All source namespaces follow `eShopLite.StoreCore.*` convention (zero `StoreFx` references)
- **SC-005**: Health endpoint responds with HTTP 200 in under 100ms
- **SC-006**: Test suite achieves >80% coverage of service methods and passes with `dotnet test`
- **SC-007**: No single controller handles more than one domain's operations
- **SC-008**: No single service interface combines operations from different domains

## Architecture Decision Record

### ADR-001: Upgrade Mode (In-Place Refactoring)

**Decision**: Modernize the existing codebase incrementally rather than rewriting.

**Context**: The eShopLite application is a small, well-structured monolith on .NET 9.0. The codebase already uses modern patterns (DI, interface-based services, EF Core).

**Consequences**: Git history preserved. Risk is lower per change. Must maintain backward compatibility throughout.

### ADR-002: Monolith-First Decomposition

**Decision**: Clean up domain boundaries within the monolith before any service extraction.

**Context**: Extracting services from a coupled monolith creates distributed coupling — worse than the original. Domain isolation within a monolith is a prerequisite.

**Consequences**: Phase 1-3 stay within a single solution. Service extraction (Phase 4+) is deferred to a future spec.

### ADR-003: System.Text.Json over Newtonsoft.Json

**Decision**: Replace Newtonsoft.Json with the built-in System.Text.Json serializer.

**Context**: System.Text.Json is the default in ASP.NET Core, offers better performance, and eliminates an external dependency. The models use simple `[JsonProperty]` attributes that map directly to `[JsonPropertyName]`.

**Consequences**: Must verify JSON output format remains identical. May need `JsonSerializerOptions` configuration with `PropertyNamingPolicy.CamelCase`.
