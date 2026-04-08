# Implementation Plan: eShopLite Modernization

**Branch**: `1-eshoplite-modernization` | **Date**: 2026-04-08 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `.github/modernize/1-eshoplite-modernization/spec.md`
**Mode**: UPGRADE (in-place refactoring)

## Summary

Modernize the eShopLite ASP.NET Core MVC monolith through three incremental phases: (1) domain separation to establish clean Product Catalog and Store Locations boundaries, (2) dependency modernization to replace Newtonsoft.Json with System.Text.Json, remove SystemWebAdapters, and adopt async patterns, and (3) code quality improvements including namespace unification, view models, health checks, structured logging, and an xUnit test project. All changes are in-place refactors within the existing solution, preserving backward compatibility for all routes.

**Requirements**: 12 functional requirements (REQ-001 to REQ-012)
**User Stories**: 4 (US1-US4), mapped to 3 implementation phases
**Success Criteria**: 8 measurable outcomes (SC-001 to SC-008)
**ADRs**: 3 architecture decisions

## Technical Context

**Language/Version**: C# / .NET 9.0 (`net9.0`)
**Primary Dependencies**: ASP.NET Core MVC 9.0, EF Core 9.0.0 (InMemory), YARP 2.0.1
**Dependencies to Remove**: Newtonsoft.Json 13.0.3, SystemWebAdapters 1.3.0
**Storage**: EF Core InMemory provider (configurable for SQL Server/PostgreSQL)
**Testing**: xUnit + Moq + Microsoft.AspNetCore.Mvc.Testing
**Target Platform**: Windows/Linux server (.NET 9.0 runtime)
**Project Type**: Single ASP.NET Core MVC web application (monolith)
**Constraints**: Backward compatibility for all existing URLs; single deployable unit throughout

## Constitution Check

*GATE: Verified against `.github/modernize/constitution.md` v1.0.0*

| # | Principle | Status | Notes |
|---|-----------|--------|-------|
| I | Incremental Migration | ✅ PASS | 3 phases, each independently deployable with build gates |
| II | Domain-Driven Decomposition | ✅ PASS | Phase 1 establishes Product Catalog and Store Locations boundaries |
| III | API-First Design | ✅ PASS | Service interfaces defined before implementation; contracts/ generated |
| IV | Modern .NET Patterns | ✅ PASS | System.Text.Json, async/await, health checks planned |
| V | Testability & Quality | ✅ PASS | Phase 3 adds xUnit project; interfaces preserved throughout |
| VI | Cloud-Native Readiness | ✅ PASS | Health checks, structured logging, externalized config planned |

**Architecture constraints verified**:
- ✅ Single solution maintained (REQ-012)
- ✅ Namespace unification planned (REQ-005)
- ✅ Backward compatibility maintained (REQ-002)
- ✅ Seed data extraction planned (REQ-006)
- ✅ No premature service extraction

## Project Structure

### Documentation (this feature)

```text
.github/modernize/1-eshoplite-modernization/
├── spec.md                 # Feature specification
├── plan.md                 # This file
├── research.md             # Phase 0 — technology research decisions
├── data-model.md           # Phase 1 — entity and type system
├── quickstart.md           # Developer setup and validation checklist
├── contracts/
│   └── service-interfaces.md  # Internal service contracts
├── checkpoints/
│   └── spec-to-plan.yaml     # Requirement traceability
└── tasks.md                # Phase 2 output (NOT created by plan)
```

### Source Code (post-modernization target)

```text
src/eShopLite.StoreCore/
├── Controllers/
│   ├── HomeController.cs           # Index only
│   ├── ProductsController.cs       # NEW — Products domain
│   └── StoresController.cs         # NEW — Stores domain
├── Data/
│   ├── StoreDbContext.cs            # MODIFIED — uses ApplyConfigurationsFromAssembly
│   └── Configuration/
│       ├── ProductConfiguration.cs  # NEW — seed data + entity config
│       └── StoreInfoConfiguration.cs # NEW — seed data + entity config
├── Models/
│   ├── Product.cs                   # MODIFIED — System.Text.Json attributes, unified namespace
│   ├── StoreInfo.cs                 # MODIFIED — System.Text.Json attributes, unified namespace
│   └── ViewModels/
│       ├── ProductsViewModel.cs     # NEW
│       └── StoresViewModel.cs       # NEW
├── Services/
│   ├── IProductService.cs           # NEW — split from IStoreService
│   ├── IStoreLocationService.cs     # NEW — split from IStoreService
│   ├── ProductService.cs            # NEW — split from StoreService
│   └── StoreLocationService.cs      # NEW — split from StoreService
├── Views/
│   ├── _ViewImports.cshtml          # MODIFIED — updated using
│   ├── Products/                    # MOVED from Home/
│   │   └── Products.cshtml          # MODIFIED — uses ProductsViewModel
│   ├── Stores/                      # MOVED from Home/
│   │   └── Stores.cshtml            # MODIFIED — uses StoresViewModel
│   ├── Home/
│   │   └── Index.cshtml             # UNCHANGED
│   └── Shared/
│       ├── _Layout.cshtml           # MODIFIED — navigation links
│       └── Error.cshtml             # UNCHANGED
├── Program.cs                       # MODIFIED — new DI, health checks, no SystemWebAdapters
└── eShopLite.StoreCore.csproj       # MODIFIED — removed packages, added health check ref

tests/eShopLite.StoreCore.Tests/
├── eShopLite.StoreCore.Tests.csproj # NEW
├── Services/
│   ├── ProductServiceTests.cs       # NEW
│   └── StoreLocationServiceTests.cs # NEW
└── Controllers/
    ├── ProductsControllerTests.cs   # NEW
    └── StoresControllerTests.cs     # NEW
```

**Structure Decision**: Existing single-project monolith structure retained. New files added within existing folder conventions. Test project added as sibling under `tests/`.

---

## Phase 1: Foundation — Domain Separation & Infrastructure (US1)

> **Goal**: Establish clean domain boundaries. After this phase, the app runs identically but with separated controllers, services, and interfaces.
> **Gate**: `dotnet build` succeeds, all 3 routes return correct content.
> **Rollback**: Revert to pre-Phase-1 commit.

### 1.1 — Split IStoreService into domain-specific interfaces
**Requirements**: REQ-001, REQ-008 (SC-007, SC-008)

Create two new service interfaces and implementations:
- `Services/IProductService.cs` — defines `GetProducts(): IEnumerable<Product>`
- `Services/IStoreLocationService.cs` — defines `GetStores(): IEnumerable<StoreInfo>`
- `Services/ProductService.cs` — implements `IProductService` using `IStoreDbContext`
- `Services/StoreLocationService.cs` — implements `IStoreLocationService` using `IStoreDbContext`
- Update DI registrations in `Program.cs`
- Delete original `IStoreService` and `StoreService` (after all consumers migrated)

**Files created**: `IProductService.cs`, `IStoreLocationService.cs`, `ProductService.cs`, `StoreLocationService.cs`
**Files modified**: `Program.cs`, `StoreService.cs` (then deleted)

### 1.2 — Split HomeController into domain controllers
**Requirements**: REQ-001, REQ-002 (SC-002, SC-007)

- Create `Controllers/ProductsController.cs` with `[Route("Home")]` and `Products()` action
- Create `Controllers/StoresController.cs` with `[Route("Home")]` and `Stores()` action
- Reduce `HomeController` to only `Index()` action
- Move views: `Views/Home/Products.cshtml` → `Views/Products/Products.cshtml`
- Move views: `Views/Home/Stores.cshtml` → `Views/Stores/Stores.cshtml`
- Update `_Layout.cshtml` navigation links to use new controller names

**Files created**: `ProductsController.cs`, `StoresController.cs`
**Files modified**: `HomeController.cs`, `_Layout.cshtml`
**Files moved**: `Products.cshtml`, `Stores.cshtml`

### 1.3 — Extract seed data into IEntityTypeConfiguration classes
**Requirements**: REQ-006

- Create `Data/Configuration/ProductConfiguration.cs` implementing `IEntityTypeConfiguration<Product>`
- Create `Data/Configuration/StoreInfoConfiguration.cs` implementing `IEntityTypeConfiguration<StoreInfo>`
- Modify `StoreDbContext.OnModelCreating` to call `ApplyConfigurationsFromAssembly`
- Remove inline seed data from `OnModelCreating`

**Files created**: `ProductConfiguration.cs`, `StoreInfoConfiguration.cs`
**Files modified**: `StoreDbContext.cs`

### Phase 1 Build Gate

```bash
dotnet build src/eShopLite.StoreCore/eShopLite.StoreCore.csproj
dotnet run --project src/eShopLite.StoreCore
# Verify: /, /Home/Products, /Home/Stores all work
```

---

## Phase 2: Dependency Modernization (US2)

> **Goal**: Remove legacy dependencies, adopt modern .NET patterns. After this phase, Newtonsoft.Json and SystemWebAdapters are gone, data access is async.
> **Gate**: `dotnet build` succeeds, no Newtonsoft/SystemWebAdapters references, routes work.
> **Rollback**: Revert to pre-Phase-2 commit.
> **Prerequisite**: Phase 1 complete.

### 2.1 — Replace Newtonsoft.Json with System.Text.Json
**Requirements**: REQ-003 (SC-003)

- In `Product.cs`: replace `using Newtonsoft.Json;` → `using System.Text.Json.Serialization;`, replace `[JsonProperty("x")]` → `[JsonPropertyName("x")]`
- In `StoreInfo.cs`: same replacements
- Remove `<PackageReference Include="Newtonsoft.Json" ... />` from `.csproj`
- Verify build succeeds

**Files modified**: `Product.cs`, `StoreInfo.cs`, `eShopLite.StoreCore.csproj`

### 2.2 — Evaluate and remove SystemWebAdapters
**Requirements**: REQ-011

- Confirm no `System.Web` types are used in any source file (verified in research R-002)
- Remove `builder.Services.AddSystemWebAdapters()` from `Program.cs`
- Remove `app.UseSystemWebAdapters()` from `Program.cs`
- Remove `<PackageReference Include="Microsoft.AspNetCore.SystemWebAdapters.CoreServices" ... />` from `.csproj`

**Files modified**: `Program.cs`, `eShopLite.StoreCore.csproj`

### 2.3 — Convert data access to async/await
**Requirements**: REQ-004

- Update `IProductService.GetProducts()` → `GetProductsAsync(): Task<IEnumerable<Product>>`
- Update `IStoreLocationService.GetStores()` → `GetStoresAsync(): Task<IEnumerable<StoreInfo>>`
- Update implementations to use `await _context.Products.ToListAsync()`
- Update controller actions to `async Task<ActionResult>`
- Add `using Microsoft.EntityFrameworkCore;` where needed for `ToListAsync`

**Files modified**: `IProductService.cs`, `IStoreLocationService.cs`, `ProductService.cs`, `StoreLocationService.cs`, `ProductsController.cs`, `StoresController.cs`

### Phase 2 Build Gate

```bash
dotnet build src/eShopLite.StoreCore/eShopLite.StoreCore.csproj
# Verify: zero Newtonsoft.Json references
# Verify: zero SystemWebAdapters references
# Verify: all routes work
```

---

## Phase 3: Code Quality & Testing (US3, US4)

> **Goal**: Unify namespaces, add view models, health checks, logging, and test project. After this phase, all success criteria are met.
> **Gate**: `dotnet build eShopLite.sln` succeeds, `dotnet test` passes, `/health` returns 200.
> **Rollback**: Revert to pre-Phase-3 commit.
> **Prerequisite**: Phase 2 complete.

### 3.1 — Unify namespaces under eShopLite.StoreCore.*
**Requirements**: REQ-005 (SC-004)

- Rename `eShopLite.StoreFx.Controllers` → `eShopLite.StoreCore.Controllers` in all controller files
- Rename `eShopLite.StoreFx.Models` → `eShopLite.StoreCore.Models` in model files
- Update all `using eShopLite.StoreFx.*` statements across the codebase
- Update `_ViewImports.cshtml` and view `@using` directives
- Atomic commit — all namespace changes in a single commit

**Files modified**: All `.cs` files with `StoreFx` references, `_ViewImports.cshtml`, `Products.cshtml`, `Stores.cshtml`

### 3.2 — Replace ViewBag with strongly-typed view models
**Requirements**: REQ-007

- Create `Models/ViewModels/ProductsViewModel.cs` with `Products` and `Message` properties
- Create `Models/ViewModels/StoresViewModel.cs` with `Stores` and `Message` properties
- Update `ProductsController.Products()` to pass `ProductsViewModel`
- Update `StoresController.Stores()` to pass `StoresViewModel`
- Update `Products.cshtml` → `@model ProductsViewModel`, replace `ViewBag.Message` references
- Update `Stores.cshtml` → `@model StoresViewModel`, replace `ViewBag.Message` references

**Files created**: `ProductsViewModel.cs`, `StoresViewModel.cs`
**Files modified**: `ProductsController.cs`, `StoresController.cs`, `Products.cshtml`, `Stores.cshtml`

### 3.3 — Add structured logging with ILogger\<T\>
**Requirements**: REQ-009

- Inject `ILogger<ProductsController>` in `ProductsController`
- Inject `ILogger<StoresController>` in `StoresController`
- Inject `ILogger<ProductService>` in `ProductService`
- Inject `ILogger<StoreLocationService>` in `StoreLocationService`
- Add log statements for action entry and data retrieval counts

**Files modified**: `ProductsController.cs`, `StoresController.cs`, `ProductService.cs`, `StoreLocationService.cs`

### 3.4 — Add health check endpoint
**Requirements**: REQ-008 (SC-005)

- Add `builder.Services.AddHealthChecks()` to `Program.cs`
- Add `app.MapHealthChecks("/health")` to endpoint configuration
- Verify `/health` returns HTTP 200

**Files modified**: `Program.cs`

### 3.5 — Add xUnit test project
**Requirements**: REQ-010 (SC-006)

- Create `tests/eShopLite.StoreCore.Tests/eShopLite.StoreCore.Tests.csproj`
- Add project to `eShopLite.sln`
- Packages: xunit, xunit.runner.visualstudio, Microsoft.NET.Test.Sdk, Moq
- Create `Services/ProductServiceTests.cs` — test `GetProductsAsync` with mocked DbContext
- Create `Services/StoreLocationServiceTests.cs` — test `GetStoresAsync` with mocked DbContext
- Create `Controllers/ProductsControllerTests.cs` — test `Products` action with mocked service
- Create `Controllers/StoresControllerTests.cs` — test `Stores` action with mocked service
- Include edge case: empty collection returns (not null or throw)

**Files created**: `.csproj`, 4 test classes
**Solution modified**: `eShopLite.sln`

### Phase 3 Build & Test Gate

```bash
dotnet build eShopLite.sln
dotnet test eShopLite.sln
dotnet run --project src/eShopLite.StoreCore
# Verify: /health returns 200
# Verify: all routes work
# Verify: zero StoreFx references
# Verify: zero ViewBag.Message usage
```

---

## Requirement-to-Phase Traceability

| Requirement | Description | Phase | Items |
|-------------|-------------|-------|-------|
| REQ-001 | Separate Product/Store into distinct controller/service pairs | Phase 1 | 1.1, 1.2 |
| REQ-002 | Maintain backward URL compatibility | Phase 1 | 1.2 |
| REQ-003 | Replace Newtonsoft.Json → System.Text.Json | Phase 2 | 2.1 |
| REQ-004 | Convert to async/await pattern | Phase 2 | 2.3 |
| REQ-005 | Unify namespaces under eShopLite.StoreCore.* | Phase 3 | 3.1 |
| REQ-006 | Extract seed data from OnModelCreating | Phase 1 | 1.3 |
| REQ-007 | Replace ViewBag → strongly-typed view models | Phase 3 | 3.2 |
| REQ-008 | Expose /health endpoint | Phase 3 | 3.4 |
| REQ-009 | Structured logging via ILogger\<T\> | Phase 3 | 3.3 |
| REQ-010 | xUnit test project with unit tests | Phase 3 | 3.5 |
| REQ-011 | Evaluate and remove SystemWebAdapters | Phase 2 | 2.2 |
| REQ-012 | Keep single deployable unit | All | All (constraint) |

## Success Criteria Mapping

| Criterion | Description | Verification Phase |
|-----------|-------------|-------------------|
| SC-001 | Zero build warnings/errors | Phase 3 final gate |
| SC-002 | All routes return correct content | Phase 1 gate + regression |
| SC-003 | Newtonsoft.Json removed from .csproj | Phase 2 gate |
| SC-004 | Zero StoreFx namespace references | Phase 3 gate |
| SC-005 | /health responds 200 in < 100ms | Phase 3 gate |
| SC-006 | >80% service coverage, dotnet test passes | Phase 3 gate |
| SC-007 | No controller handles multiple domains | Phase 1 gate |
| SC-008 | No service combines domains | Phase 1 gate |

## Risk Assessment

| Risk | Impact | Likelihood | Mitigation |
|------|--------|------------|------------|
| Namespace rename breaks Razor views | Build failure | Medium | Atomic commit; update all `@using` in same change |
| Route regression after controller split | 404 errors for users | Medium | `[Route("Home")]` attribute routing; manual verification |
| Async conversion introduces deadlocks | Runtime hang | Low | No `.Result` or `.Wait()` calls; all-async chain |
| ViewBag removal breaks view rendering | Runtime error | Low | Compile-time checked with `@model` directive |
| Test mocks don't match async interfaces | Test compilation failure | Low | Write tests after async conversion |

## Parallelization Opportunities

- **Within Phase 1**: Items 1.1 and 1.3 can be done in parallel (service split and seed data extraction are independent). Item 1.2 depends on 1.1.
- **Within Phase 2**: Items 2.1 and 2.2 can be done in parallel (Newtonsoft removal and SystemWebAdapters removal are independent). Item 2.3 depends on 1.1.
- **Within Phase 3**: Items 3.1 must be first. Then 3.2, 3.3, 3.4 can be parallel. Item 3.5 must be last (tests cover final code).

## Complexity Tracking

No constitution violations requiring justification. All changes stay within the single-solution constraint.
