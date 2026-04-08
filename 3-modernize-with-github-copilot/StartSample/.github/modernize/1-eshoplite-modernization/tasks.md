# eShopLite Modernization — Consolidated Task Breakdown

**Feature**: eShopLite Modernization
**Spec**: [spec.md](spec.md) | **Plan**: [plan.md](plan.md)
**Total Tasks**: 56 (T100–T114, T200–T216, T300–T323)
**Phases**: 3
**Generated**: 2026-04-08

---

## Task Summary (All Phases)

| Phase | Range | Count | Plan Items | Requirements |
|-------|-------|-------|------------|--------------|
| Phase 1 — Domain Separation & Infrastructure | T100–T114 | 15 | 1.1, 1.2, 1.3 | REQ-001, REQ-002, REQ-006 |
| Phase 2 — Dependency Modernization | T200–T216 | 17 | 2.1, 2.2, 2.3 | REQ-003, REQ-004, REQ-011 |
| Phase 3 — Code Quality, Observability & Tests | T300–T323 | 24 | 3.1, 3.2, 3.3, 3.4, 3.5 | REQ-005, REQ-007, REQ-008, REQ-009, REQ-010, REQ-012 |

---

# Phase 1: Domain Separation & Infrastructure Foundation

**Phase ID**: Phase-1
**User Story**: US1 — Domain Separation within Monolith
**Requirements**: REQ-001 (Domain separation), REQ-002 (Backward compatibility), REQ-006 (Seed data extraction)
**Success Criteria**: SC-002, SC-007, SC-008
**Gate**: `dotnet build` succeeds, `/`, `/Home/Products`, `/Home/Stores` all return correct content
**Task IDs**: T100–T199 (offset 100)

---

## Plan Item 1.1 — Split IStoreService into Domain-Specific Interfaces

### T100 — Create IProductService interface

**Title**: Define `IProductService` interface for Product Catalog domain
**Plan**: [Plan:1.1]
**Priority**: P1
**Complexity**: Low
**Dependencies**: None (can start immediately)
**Parallelizable**: [P] — independent of T103, T104

**Description**:
Create a new file `Services/IProductService.cs` defining the `IProductService` interface with a single method `GetProducts()` returning `IEnumerable<Product>`. This establishes the Product Catalog domain boundary at the service contract level.

> **Note**: The method signature stays synchronous (`IEnumerable<Product> GetProducts()`) in Phase 1. Async conversion happens in Phase 2 (Plan:2.3). This keeps Phase 1 focused on separation only.

**Files to create**:
- `src/eShopLite.StoreCore/Services/IProductService.cs`

**Acceptance criteria**:
- [ ] File exists at `Services/IProductService.cs`
- [ ] Interface declares `IEnumerable<Product> GetProducts()`
- [ ] Namespace is `eShopLite.StoreCore.Services`
- [ ] Uses `eShopLite.StoreFx.Models` for `Product` type (namespace unification deferred to Phase 3)
- [ ] File compiles without errors

---

### T101 — Create IStoreLocationService interface

**Title**: Define `IStoreLocationService` interface for Store Locations domain
**Plan**: [Plan:1.1]
**Priority**: P1
**Complexity**: Low
**Dependencies**: None (can start immediately)
**Parallelizable**: [P] — independent of T100, T103, T104

**Description**:
Create a new file `Services/IStoreLocationService.cs` defining the `IStoreLocationService` interface with a single method `GetStores()` returning `IEnumerable<StoreInfo>`. This establishes the Store Locations domain boundary.

**Files to create**:
- `src/eShopLite.StoreCore/Services/IStoreLocationService.cs`

**Acceptance criteria**:
- [ ] File exists at `Services/IStoreLocationService.cs`
- [ ] Interface declares `IEnumerable<StoreInfo> GetStores()`
- [ ] Namespace is `eShopLite.StoreCore.Services`
- [ ] Uses `eShopLite.StoreFx.Models` for `StoreInfo` type
- [ ] File compiles without errors

---

### T102 — Create ProductService implementation

**Title**: Implement `ProductService` with `IStoreDbContext` dependency
**Plan**: [Plan:1.1]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T100 (needs `IProductService` interface)

**Description**:
Create `Services/ProductService.cs` implementing `IProductService`. The class takes `IStoreDbContext` via constructor injection and returns `_context.Products.ToList()` from `GetProducts()`. This is extracted from the existing `StoreService.GetProducts()` method.

**Files to create**:
- `src/eShopLite.StoreCore/Services/ProductService.cs`

**Source reference**: Extract logic from [StoreService.cs](src/eShopLite.StoreCore/Services/StoreService.cs#L27-L30) `GetProducts()` method.

**Acceptance criteria**:
- [ ] Class `ProductService` implements `IProductService`
- [ ] Constructor accepts `IStoreDbContext`, throws `ArgumentNullException` if null
- [ ] `GetProducts()` returns `_context.Products.ToList()`
- [ ] File compiles without errors

---

### T103 — Create StoreLocationService implementation

**Title**: Implement `StoreLocationService` with `IStoreDbContext` dependency
**Plan**: [Plan:1.1]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T101 (needs `IStoreLocationService` interface)
**Parallelizable**: [P] — independent of T102

**Description**:
Create `Services/StoreLocationService.cs` implementing `IStoreLocationService`. The class takes `IStoreDbContext` via constructor injection and returns `_context.Stores.ToList()` from `GetStores()`. This is extracted from the existing `StoreService.GetStores()` method.

**Files to create**:
- `src/eShopLite.StoreCore/Services/StoreLocationService.cs`

**Source reference**: Extract logic from [StoreService.cs](src/eShopLite.StoreCore/Services/StoreService.cs#L32-L35) `GetStores()` method.

**Acceptance criteria**:
- [ ] Class `StoreLocationService` implements `IStoreLocationService`
- [ ] Constructor accepts `IStoreDbContext`, throws `ArgumentNullException` if null
- [ ] `GetStores()` returns `_context.Stores.ToList()`
- [ ] File compiles without errors

---

### T104 — Update DI registrations for new services

**Title**: Register `IProductService` and `IStoreLocationService` in DI container
**Plan**: [Plan:1.1]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T102, T103 (implementations must exist)

**Description**:
Modify `Program.cs` to register the two new service interfaces alongside (not replacing) the existing `IStoreService` registration. Both old and new registrations coexist temporarily so that `HomeController` (still using `IStoreService`) and the new controllers (using the split interfaces) both resolve correctly.

Add these registrations:
```csharp
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IStoreLocationService, StoreLocationService>();
```

Add the corresponding `using` statements for the new types.

**Files to modify**:
- `src/eShopLite.StoreCore/Program.cs`

**Acceptance criteria**:
- [ ] `IProductService` registered as scoped → `ProductService`
- [ ] `IStoreLocationService` registered as scoped → `StoreLocationService`
- [ ] Existing `IStoreService` registration remains (removed in T109)
- [ ] Application starts without DI resolution errors
- [ ] `dotnet build` succeeds

---

## Plan Item 1.2 — Split HomeController into Domain Controllers

### T105 — Create ProductsController

**Title**: Create `ProductsController` with `Products()` action and `[Route("Home")]` for backward compatibility
**Plan**: [Plan:1.2]
**Priority**: P1
**Complexity**: Medium
**Dependencies**: T100, T102, T104 (needs `IProductService` registered)

**Description**:
Create `Controllers/ProductsController.cs` with:
- `[Route("Home")]` class-level attribute for backward-compatible `/Home/Products` URL
- Constructor injecting `IProductService`
- `Products()` action that calls `_productService.GetProducts()`, sets `ViewBag.Message`, and returns `View(products)`

The `[Route("Home")]` attribute ensures that `/Home/Products` continues to resolve to this controller's `Products` action, satisfying REQ-002.

**Files to create**:
- `src/eShopLite.StoreCore/Controllers/ProductsController.cs`

**Route verification**: `GET /Home/Products` must return the same HTML as before.

**Acceptance criteria**:
- [ ] Class has `[Route("Home")]` attribute
- [ ] Constructor injects `IProductService`
- [ ] `Products()` action returns `View(products)` with correct data
- [ ] `ViewBag.Message` set to same value as original HomeController
- [ ] Route `/Home/Products` resolves correctly

---

### T106 — Create StoresController

**Title**: Create `StoresController` with `Stores()` action and `[Route("Home")]` for backward compatibility
**Plan**: [Plan:1.2]
**Priority**: P1
**Complexity**: Medium
**Dependencies**: T101, T103, T104 (needs `IStoreLocationService` registered)
**Parallelizable**: [P] — independent of T105

**Description**:
Create `Controllers/StoresController.cs` with:
- `[Route("Home")]` class-level attribute for backward-compatible `/Home/Stores` URL
- Constructor injecting `IStoreLocationService`
- `Stores()` action that calls `_storeLocationService.GetStores()`, sets `ViewBag.Message`, and returns `View(stores)`

**Files to create**:
- `src/eShopLite.StoreCore/Controllers/StoresController.cs`

**Route verification**: `GET /Home/Stores` must return the same HTML as before.

**Acceptance criteria**:
- [ ] Class has `[Route("Home")]` attribute
- [ ] Constructor injects `IStoreLocationService`
- [ ] `Stores()` action returns `View(stores)` with correct data
- [ ] `ViewBag.Message` set to same value as original HomeController
- [ ] Route `/Home/Stores` resolves correctly

---

### T107 — Move views to new controller folders

**Title**: Move `Products.cshtml` and `Stores.cshtml` to domain-specific view folders
**Plan**: [Plan:1.2]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T105, T106 (controllers must exist for view discovery)

**Description**:
ASP.NET Core MVC resolves views by controller name. With the new `ProductsController` and `StoresController`, views must be in `Views/Products/` and `Views/Stores/` respectively.

- Create `Views/Products/` directory
- Move `Views/Home/Products.cshtml` → `Views/Products/Products.cshtml`
- Create `Views/Stores/` directory
- Move `Views/Home/Stores.cshtml` → `Views/Stores/Stores.cshtml`

View content is unchanged — only the file location changes.

**Files to move**:
- `src/eShopLite.StoreCore/Views/Home/Products.cshtml` → `src/eShopLite.StoreCore/Views/Products/Products.cshtml`
- `src/eShopLite.StoreCore/Views/Home/Stores.cshtml` → `src/eShopLite.StoreCore/Views/Stores/Stores.cshtml`

**Acceptance criteria**:
- [ ] `Views/Products/Products.cshtml` exists with original content
- [ ] `Views/Stores/Stores.cshtml` exists with original content
- [ ] Original files removed from `Views/Home/`
- [ ] `Views/Home/Index.cshtml` remains untouched
- [ ] View resolution works for both new controllers

---

### T108 — Reduce HomeController to Index only

**Title**: Remove `Products()` and `Stores()` actions from `HomeController`
**Plan**: [Plan:1.2]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T105, T106, T107 (new controllers and views must be working)

**Description**:
Modify `HomeController` to:
- Remove the `Products()` action method
- Remove the `Stores()` action method
- Remove the `IStoreService` dependency (constructor injection and field)
- The controller should only contain the `Index()` action

After this change, `HomeController` no longer depends on any service — it only serves the static Index page.

**Files to modify**:
- `src/eShopLite.StoreCore/Controllers/HomeController.cs`

**Source reference**: Current file at [HomeController.cs](src/eShopLite.StoreCore/Controllers/HomeController.cs) — remove lines 8-12 (service field/constructor) and lines 21-37 (Products/Stores actions).

**Acceptance criteria**:
- [ ] `HomeController` contains only `Index()` action
- [ ] No `IStoreService` dependency remains
- [ ] `using eShopLite.StoreCore.Services;` can be removed
- [ ] Route `/` and `/Home/Index` still work
- [ ] `dotnet build` succeeds

---

### T109 — Remove legacy IStoreService and StoreService

**Title**: Delete `IStoreService` interface and `StoreService` class, remove DI registration
**Plan**: [Plan:1.1]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T108 (all consumers must be migrated off IStoreService first)

**Description**:
Now that `HomeController` no longer uses `IStoreService`, and `ProductsController`/`StoresController` use the new split interfaces:

1. Remove the `IStoreService` interface and `StoreService` class from `Services/StoreService.cs` (delete the entire file)
2. Remove the `builder.Services.AddScoped<IStoreService, StoreService>()` line from `Program.cs`
3. Remove the `using eShopLite.StoreCore.Services;` if it was only needed for `IStoreService`

**Files to delete**:
- `src/eShopLite.StoreCore/Services/StoreService.cs`

**Files to modify**:
- `src/eShopLite.StoreCore/Program.cs` (remove `IStoreService` registration)

**Acceptance criteria**:
- [ ] `StoreService.cs` no longer exists
- [ ] No `IStoreService` references remain in the codebase
- [ ] DI registration for `IStoreService` removed from `Program.cs`
- [ ] `dotnet build` succeeds with no errors
- [ ] No runtime DI resolution failures

---

### T110 — Update _Layout.cshtml navigation links

**Title**: Update navbar links to reference new controller names
**Plan**: [Plan:1.2]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T105, T106 (new controllers must exist)

**Description**:
Update `_Layout.cshtml` navigation links. The current links use `@Html.ActionLink("Products", "Products", "Home", ...)` and `@Html.ActionLink("Stores", "Stores", "Home", ...)`. Since we're using `[Route("Home")]` on the new controllers, the existing links will continue to work via convention routing. However, the links should be updated to reference the actual controller names for correctness:

- Change `"Home"` controller reference to `"Products"` for the Products link
- Change `"Home"` controller reference to `"Stores"` for the Stores link

> **Important**: Verify that both the old URL pattern (`/Home/Products`) and the ActionLink-generated URLs resolve correctly. If `[Route("Home")]` is used on the new controllers, the ActionLink with controller name `"Products"` might generate `/Products/Products` instead of `/Home/Products`. In that case, keep the links pointing to `"Home"` controller to preserve URL generation. Test this explicitly.

**Files to modify**:
- `src/eShopLite.StoreCore/Views/Shared/_Layout.cshtml`

**Acceptance criteria**:
- [ ] Navigation link for Products generates `/Home/Products` URL
- [ ] Navigation link for Stores generates `/Home/Stores` URL
- [ ] Both links render correctly in the browser
- [ ] No broken navigation after controller split

---

## Plan Item 1.3 — Extract Seed Data into IEntityTypeConfiguration Classes

### T111 — Create ProductConfiguration for seed data

**Title**: Extract Product seed data into `IEntityTypeConfiguration<Product>` class
**Plan**: [Plan:1.3]
**Priority**: P1
**Complexity**: Low
**Dependencies**: None (can start immediately)
**Parallelizable**: [P] — independent of T100-T110, T112

**Description**:
Create `Data/Configuration/ProductConfiguration.cs` implementing `IEntityTypeConfiguration<Product>`. Move the 9 product seed data entries from `StoreDbContext.OnModelCreating` into the `Configure` method of this class.

**Files to create**:
- `src/eShopLite.StoreCore/Data/Configuration/ProductConfiguration.cs`

**Source reference**: Seed data currently at [StoreDbContext.cs](src/eShopLite.StoreCore/Data/StoreDbContext.cs#L30-L42) — the `products` list.

**Acceptance criteria**:
- [ ] Class implements `IEntityTypeConfiguration<Product>`
- [ ] `Configure(EntityTypeBuilder<Product> builder)` calls `builder.HasData(...)` with all 9 products
- [ ] All product entries match original seed data exactly (same IDs, names, prices, etc.)
- [ ] Namespace is `eShopLite.StoreCore.Data.Configuration`
- [ ] File compiles without errors

---

### T112 — Create StoreInfoConfiguration for seed data

**Title**: Extract StoreInfo seed data into `IEntityTypeConfiguration<StoreInfo>` class
**Plan**: [Plan:1.3]
**Priority**: P1
**Complexity**: Low
**Dependencies**: None (can start immediately)
**Parallelizable**: [P] — independent of T100-T110, T111

**Description**:
Create `Data/Configuration/StoreInfoConfiguration.cs` implementing `IEntityTypeConfiguration<StoreInfo>`. Move the 9 store location seed data entries from `StoreDbContext.OnModelCreating` into the `Configure` method of this class.

**Files to create**:
- `src/eShopLite.StoreCore/Data/Configuration/StoreInfoConfiguration.cs`

**Source reference**: Seed data currently at [StoreDbContext.cs](src/eShopLite.StoreCore/Data/StoreDbContext.cs#L44-L55) — the `stores` list.

**Acceptance criteria**:
- [ ] Class implements `IEntityTypeConfiguration<StoreInfo>`
- [ ] `Configure(EntityTypeBuilder<StoreInfo> builder)` calls `builder.HasData(...)` with all 9 stores
- [ ] All store entries match original seed data exactly (same IDs, names, cities, etc.)
- [ ] Namespace is `eShopLite.StoreCore.Data.Configuration`
- [ ] File compiles without errors

---

### T113 — Refactor StoreDbContext to use ApplyConfigurationsFromAssembly

**Title**: Replace inline seed data in `OnModelCreating` with assembly-scanned configurations
**Plan**: [Plan:1.3]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T111, T112 (configuration classes must exist)

**Description**:
Modify `StoreDbContext.OnModelCreating` to:
1. Remove all inline seed data (the `products` list, the `stores` list, and the `HasData` calls)
2. Replace with a single call: `modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly)`

This auto-discovers all `IEntityTypeConfiguration<T>` implementations in the assembly.

**Files to modify**:
- `src/eShopLite.StoreCore/Data/StoreDbContext.cs`

**Acceptance criteria**:
- [ ] `OnModelCreating` contains only `base.OnModelCreating(modelBuilder)` and `ApplyConfigurationsFromAssembly` call
- [ ] No inline seed data remains in `StoreDbContext`
- [ ] All 9 products and 9 stores still appear when application runs
- [ ] `dotnet build` succeeds

---

## Phase 1 Build Gate

### T114 — Phase 1 integration verification

**Title**: Verify Phase 1 build gate — build, run, and test all routes
**Plan**: [Plan:1.1, Plan:1.2, Plan:1.3]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T104, T108, T109, T110, T113 (all Phase 1 tasks complete)

**Description**:
Execute the Phase 1 build gate to verify all changes work together:

```bash
# 1. Build must succeed with zero errors
dotnet build src/eShopLite.StoreCore/eShopLite.StoreCore.csproj

# 2. Run the application
dotnet run --project src/eShopLite.StoreCore

# 3. Verify routes (manual or curl)
# GET / → Index page renders
# GET /Home/Products → Products page renders with 9 products
# GET /Home/Stores → Stores page renders with 9 stores
```

**Verification checklist**:
- [ ] `dotnet build` exits with code 0, zero errors, zero warnings
- [ ] Application starts without exceptions
- [ ] `GET /` returns Index page (SC-002)
- [ ] `GET /Home/Products` returns Products page with 9 products (SC-002, REQ-002)
- [ ] `GET /Home/Stores` returns Stores page with 9 stores (SC-002, REQ-002)
- [ ] `HomeController` only has `Index()` action (SC-007)
- [ ] `ProductsController` only has `Products()` action (SC-007)
- [ ] `StoresController` only has `Stores()` action (SC-007)
- [ ] `IProductService` only has product operations (SC-008)
- [ ] `IStoreLocationService` only has store operations (SC-008)
- [ ] No `StoreService.cs` file exists
- [ ] Seed data loads correctly (9 products + 9 stores from configuration classes)

---

## Phase 1 Task Summary

| Task | Title | Plan | Complexity | Dependencies | Parallel |
|------|-------|------|------------|--------------|----------|
| T100 | Create `IProductService` interface | 1.1 | Low | — | [P] |
| T101 | Create `IStoreLocationService` interface | 1.1 | Low | — | [P] |
| T102 | Create `ProductService` implementation | 1.1 | Low | T100 | |
| T103 | Create `StoreLocationService` implementation | 1.1 | Low | T101 | [P] |
| T104 | Update DI registrations for new services | 1.1 | Low | T102, T103 | |
| T105 | Create `ProductsController` | 1.2 | Medium | T100, T102, T104 | |
| T106 | Create `StoresController` | 1.2 | Medium | T101, T103, T104 | [P] |
| T107 | Move views to new controller folders | 1.2 | Low | T105, T106 | |
| T108 | Reduce `HomeController` to Index only | 1.2 | Low | T105, T106, T107 | |
| T109 | Remove legacy `IStoreService` and `StoreService` | 1.1 | Low | T108 | |
| T110 | Update `_Layout.cshtml` navigation links | 1.2 | Low | T105, T106 | |
| T111 | Create `ProductConfiguration` for seed data | 1.3 | Low | — | [P] |
| T112 | Create `StoreInfoConfiguration` for seed data | 1.3 | Low | — | [P] |
| T113 | Refactor `StoreDbContext` to use `ApplyConfigurationsFromAssembly` | 1.3 | Low | T111, T112 | |
| T114 | Phase 1 integration verification | 1.1–1.3 | Low | All above | |

**Total tasks**: 15
**Critical path**: T100 → T102 → T104 → T105 → T107 → T108 → T109 → T114
**Max parallelism**: T100, T101, T111, T112 can all start simultaneously

## Phase 1 Dependency Graph

```
T100 (IProductService) ──┐
                         ├─→ T102 (ProductService) ──┐
T101 (IStoreLocationService)─→ T103 (StoreLocationService)─┤
                                                      ├─→ T104 (DI registration) ─┐
                                                      │                            │
T111 (ProductConfiguration) ──┐                        │                            ├─→ T105 (ProductsController) ──┐
T112 (StoreInfoConfiguration)─┤                        │                            ├─→ T106 (StoresController) ────┤
                              ├─→ T113 (StoreDbContext)│                            ├─→ T110 (_Layout links) ──────┤
                                                       │                            │                              │
                                                       │                            │   T107 (Move views) ←────────┤
                                                       │                            │         │                    │
                                                       │                            │   T108 (Reduce HomeController)│
                                                       │                            │         │                    │
                                                       │                            │   T109 (Remove StoreService) │
                                                       │                            │         │                    │
                                                       └────────────────────────────────→ T114 (Build gate) ←──────┘
```

## Phase 1 Requirement Traceability

| Requirement | Tasks |
|-------------|-------|
| REQ-001 (Domain separation) | T100, T101, T102, T103, T104, T105, T106, T107, T108, T109 |
| REQ-002 (Backward compatibility) | T105, T106, T107, T110, T114 |
| REQ-006 (Seed data extraction) | T111, T112, T113 |

---

# Phase 2: Dependency Modernization — Task Breakdown

**Phase ID**: Phase-2
**Phase Title**: Dependency Modernization
**User Story**: US2
**Prerequisites**: Phase 1 complete (domain separation done — split controllers, services, and seed data extraction in place)
**Plan Items**: 2.1, 2.2, 2.3
**Requirements Covered**: REQ-003, REQ-004, REQ-011
**Task ID Range**: T200–T216

---

## Item 2.1 — Replace Newtonsoft.Json with System.Text.Json

**Requirement**: REQ-003 — System MUST replace Newtonsoft.Json with System.Text.Json while preserving JSON serialization format
**Success Criterion**: SC-003

---

### T200 — Replace Newtonsoft.Json attributes in Product.cs

**[Plan:2.1] | Complexity: Low | Dependencies: None (Phase 1 complete)**

**Description**: Replace the `Newtonsoft.Json` using directive and all `[JsonProperty("x")]` attributes in `Product.cs` with the `System.Text.Json.Serialization` equivalents using `[JsonPropertyName("x")]`. The JSON property names (lowercase camelCase) must remain identical to preserve serialization compatibility.

**Files to modify**:
- `src/eShopLite.StoreCore/Models/Product.cs`

**Changes**:
1. Replace `using Newtonsoft.Json;` → `using System.Text.Json.Serialization;`
2. Replace each `[JsonProperty("x")]` → `[JsonPropertyName("x")]` (5 properties: id, name, description, price, imageUrl)

**Acceptance Criteria**:
- [ ] No `Newtonsoft.Json` using directive in Product.cs
- [ ] All 5 properties annotated with `[JsonPropertyName("x")]` preserving original camelCase names
- [ ] File compiles without errors
- [ ] JSON output format unchanged (property names: `id`, `name`, `description`, `price`, `imageUrl`)

---

### T201 — Replace Newtonsoft.Json attributes in StoreInfo.cs

**[Plan:2.1] | Complexity: Low | Dependencies: None (Phase 1 complete)**

**Description**: Replace the `Newtonsoft.Json` using directive and all `[JsonProperty("x")]` attributes in `StoreInfo.cs` with `System.Text.Json.Serialization` equivalents using `[JsonPropertyName("x")]`. Property name mappings must remain identical.

**Files to modify**:
- `src/eShopLite.StoreCore/Models/StoreInfo.cs`

**Changes**:
1. Replace `using Newtonsoft.Json;` → `using System.Text.Json.Serialization;`
2. Replace each `[JsonProperty("x")]` → `[JsonPropertyName("x")]` (5 properties: id, name, city, state, hours)

**Acceptance Criteria**:
- [ ] No `Newtonsoft.Json` using directive in StoreInfo.cs
- [ ] All 5 properties annotated with `[JsonPropertyName("x")]` preserving original camelCase names
- [ ] File compiles without errors
- [ ] JSON output format unchanged (property names: `id`, `name`, `city`, `state`, `hours`)

---

### T202 — Remove Newtonsoft.Json PackageReference from project file

**[Plan:2.1] | Complexity: Low | Dependencies: T200, T201**

**Description**: Remove the `Newtonsoft.Json` NuGet package reference from the project file. This must happen *after* all source files have been migrated to System.Text.Json (T200, T201) to avoid build failures.

**Files to modify**:
- `src/eShopLite.StoreCore/eShopLite.StoreCore.csproj`

**Changes**:
1. Remove `<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />`

**Acceptance Criteria**:
- [ ] No `Newtonsoft.Json` PackageReference in `.csproj`
- [ ] `dotnet restore` succeeds
- [ ] `dotnet build` succeeds

---

### T203 — Verify clean build — zero Newtonsoft.Json references

**[Plan:2.1] | Complexity: Low | Dependencies: T202**

**Description**: Run a full project build and perform a codebase-wide search to confirm no residual Newtonsoft.Json references remain anywhere in source files or project configuration.

**Verification steps**:
```bash
dotnet build src/eShopLite.StoreCore/eShopLite.StoreCore.csproj
grep -ri "Newtonsoft" src/eShopLite.StoreCore/ --include="*.cs" --include="*.csproj"
```

**Acceptance Criteria**:
- [ ] `dotnet build` succeeds with zero errors
- [ ] Zero occurrences of `Newtonsoft` in any `.cs` or `.csproj` file under `src/eShopLite.StoreCore/`
- [ ] No runtime `Newtonsoft.Json.dll` in build output (verify `bin/Debug/net9.0/` directory)

---

## Item 2.2 — Evaluate and Remove SystemWebAdapters

**Requirement**: REQ-011 — Evaluate and remove SystemWebAdapters
**Prerequisite**: Research R-002 confirmed no `System.Web` types are used in source code

---

### T204 — Audit codebase for System.Web type usage

**[Plan:2.2] | Complexity: Low | Dependencies: None (Phase 1 complete)**

**Description**: Perform a full codebase audit to confirm that no `System.Web` types (e.g., `HttpContext`, `HttpRequest`, `HttpResponse` from the `System.Web` namespace) are used anywhere. This validation gate must pass before removing the SystemWebAdapters package.

**Files to inspect** (all `.cs` files in `src/eShopLite.StoreCore/`):
- `Controllers/HomeController.cs` (post Phase 1: also `ProductsController.cs`, `StoresController.cs`)
- `Services/ProductService.cs`, `Services/StoreLocationService.cs`
- `Data/StoreDbContext.cs`
- `Program.cs`
- `Models/Product.cs`, `Models/StoreInfo.cs`

**Verification steps**:
```bash
grep -ri "System\.Web" src/eShopLite.StoreCore/ --include="*.cs" | grep -v "SystemWebAdapters"
grep -ri "HttpContext\." src/eShopLite.StoreCore/ --include="*.cs"
```

**Acceptance Criteria**:
- [ ] Zero `System.Web` namespace usages found (excluding the adapter registration lines themselves)
- [ ] No `HttpContext` accessed through legacy `System.Web` APIs
- [ ] Audit results documented (clean — safe to remove)

---

### T205 — Remove SystemWebAdapters registrations from Program.cs

**[Plan:2.2] | Complexity: Low | Dependencies: T204**

**Description**: Remove the two SystemWebAdapters middleware registrations from `Program.cs`. These are no-op calls since no System.Web types are used.

**Files to modify**:
- `src/eShopLite.StoreCore/Program.cs`

**Changes**:
1. Remove `builder.Services.AddSystemWebAdapters();` (line 6)
2. Remove `app.UseSystemWebAdapters();` (line 39)
3. Remove any associated `using` directives for SystemWebAdapters if present

**Acceptance Criteria**:
- [ ] No `AddSystemWebAdapters()` call in Program.cs
- [ ] No `UseSystemWebAdapters()` call in Program.cs
- [ ] File compiles without errors
- [ ] Application startup is not affected (remaining middleware pipeline intact)

---

### T206 — Remove SystemWebAdapters PackageReference from project file

**[Plan:2.2] | Complexity: Low | Dependencies: T205**

**Description**: Remove the `Microsoft.AspNetCore.SystemWebAdapters.CoreServices` NuGet package reference from the project file. This must happen after the code references are removed (T205).

**Files to modify**:
- `src/eShopLite.StoreCore/eShopLite.StoreCore.csproj`

**Changes**:
1. Remove `<PackageReference Include="Microsoft.AspNetCore.SystemWebAdapters.CoreServices" Version="1.3.0" />`

**Acceptance Criteria**:
- [ ] No `SystemWebAdapters` PackageReference in `.csproj`
- [ ] `dotnet restore` succeeds
- [ ] `dotnet build` succeeds

---

### T207 — Verify clean build — zero SystemWebAdapters references

**[Plan:2.2] | Complexity: Low | Dependencies: T206**

**Description**: Run a full project build and verify that no SystemWebAdapters references remain in source code, project file, or build output.

**Verification steps**:
```bash
dotnet build src/eShopLite.StoreCore/eShopLite.StoreCore.csproj
grep -ri "SystemWebAdapters\|System\.Web" src/eShopLite.StoreCore/ --include="*.cs" --include="*.csproj"
```

**Acceptance Criteria**:
- [ ] `dotnet build` succeeds with zero errors
- [ ] Zero occurrences of `SystemWebAdapters` or `System.Web` in any source or project file
- [ ] No `Microsoft.AspNetCore.SystemWebAdapters*.dll` in build output

---

## Item 2.3 — Convert Data Access to Async/Await

**Requirement**: REQ-004 — System MUST convert synchronous data access to async/await pattern
**Success Criterion**: SC-003 (modern .NET patterns)
**Note**: These tasks operate on files created in Phase 1 (split services/controllers). The file names below reflect the Phase 1 output.

---

### T208 — Add async support to IStoreDbContext interface

**[Plan:2.3] | Complexity: Low | Dependencies: None (Phase 1 complete)**

**Description**: Extend the `IStoreDbContext` interface to include `Task<int> SaveChangesAsync(CancellationToken)` method, enabling async data access patterns. The `DbSet<T>` properties already support `ToListAsync()` via EF Core extension methods, so only the SaveChanges contract needs updating.

**Files to modify**:
- `src/eShopLite.StoreCore/Data/StoreDbContext.cs`

**Changes**:
1. Add `using System.Threading;` and `using System.Threading.Tasks;` if not present
2. Add `Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);` to `IStoreDbContext` interface
3. No changes to `StoreDbContext` class needed — it inherits `SaveChangesAsync` from `DbContext`

**Acceptance Criteria**:
- [ ] `IStoreDbContext` exposes `SaveChangesAsync` method
- [ ] `StoreDbContext` compiles without errors (inherits implementation from `DbContext`)
- [ ] Existing sync `SaveChanges()` remains available (no breaking change)

---

### T209 — Convert IProductService interface to async

**[Plan:2.3] | Complexity: Low | Dependencies: None (Phase 1 complete)**

**Description**: Change the `IProductService` interface method signature from synchronous to async. This is the contract change that drives the async conversion through the service and controller layers.

**Files to modify**:
- `src/eShopLite.StoreCore/Services/IProductService.cs` (created in Phase 1)

**Changes**:
1. Add `using System.Threading.Tasks;` if not present
2. Change `IEnumerable<Product> GetProducts();` → `Task<IEnumerable<Product>> GetProductsAsync();`

**Acceptance Criteria**:
- [ ] Method returns `Task<IEnumerable<Product>>`
- [ ] Method name follows Async suffix convention: `GetProductsAsync`
- [ ] File compiles (will cause downstream compile errors in implementation — resolved in T211)

---

### T210 — Convert IStoreLocationService interface to async

**[Plan:2.3] | Complexity: Low | Dependencies: None (Phase 1 complete)**

**Description**: Change the `IStoreLocationService` interface method signature from synchronous to async.

**Files to modify**:
- `src/eShopLite.StoreCore/Services/IStoreLocationService.cs` (created in Phase 1)

**Changes**:
1. Add `using System.Threading.Tasks;` if not present
2. Change `IEnumerable<StoreInfo> GetStores();` → `Task<IEnumerable<StoreInfo>> GetStoresAsync();`

**Acceptance Criteria**:
- [ ] Method returns `Task<IEnumerable<StoreInfo>>`
- [ ] Method name follows Async suffix convention: `GetStoresAsync`
- [ ] File compiles (will cause downstream compile errors in implementation — resolved in T212)

---

### T211 — Convert ProductService implementation to async

**[Plan:2.3] | Complexity: Medium | Dependencies: T209**

**Description**: Update the `ProductService` implementation to use async/await with EF Core's `ToListAsync()` extension method. This replaces the synchronous `_context.Products.ToList()` call.

**Files to modify**:
- `src/eShopLite.StoreCore/Services/ProductService.cs` (created in Phase 1)

**Changes**:
1. Add `using Microsoft.EntityFrameworkCore;` (provides `ToListAsync` extension)
2. Add `using System.Threading.Tasks;` if not present
3. Change method signature: `public IEnumerable<Product> GetProducts()` → `public async Task<IEnumerable<Product>> GetProductsAsync()`
4. Change body: `return _context.Products.ToList();` → `return await _context.Products.ToListAsync();`

**Acceptance Criteria**:
- [ ] Method is `async` and returns `Task<IEnumerable<Product>>`
- [ ] Uses `await _context.Products.ToListAsync()` (not `.ToList()`)
- [ ] `using Microsoft.EntityFrameworkCore;` present
- [ ] No synchronous data access calls remain in file
- [ ] Implements `IProductService.GetProductsAsync()` correctly

---

### T212 — Convert StoreLocationService implementation to async

**[Plan:2.3] | Complexity: Medium | Dependencies: T210**

**Description**: Update the `StoreLocationService` implementation to use async/await with EF Core's `ToListAsync()` extension method.

**Files to modify**:
- `src/eShopLite.StoreCore/Services/StoreLocationService.cs` (created in Phase 1)

**Changes**:
1. Add `using Microsoft.EntityFrameworkCore;` (provides `ToListAsync` extension)
2. Add `using System.Threading.Tasks;` if not present
3. Change method signature: `public IEnumerable<StoreInfo> GetStores()` → `public async Task<IEnumerable<StoreInfo>> GetStoresAsync()`
4. Change body: `return _context.Stores.ToList();` → `return await _context.Stores.ToListAsync();`

**Acceptance Criteria**:
- [ ] Method is `async` and returns `Task<IEnumerable<StoreInfo>>`
- [ ] Uses `await _context.Stores.ToListAsync()` (not `.ToList()`)
- [ ] `using Microsoft.EntityFrameworkCore;` present
- [ ] No synchronous data access calls remain in file
- [ ] Implements `IStoreLocationService.GetStoresAsync()` correctly

---

### T213 — Convert ProductsController action to async

**[Plan:2.3] | Complexity: Medium | Dependencies: T211**

**Description**: Update the `ProductsController.Products()` action to be async, awaiting the service call. This completes the async chain from controller → service → EF Core for the Products domain.

**Files to modify**:
- `src/eShopLite.StoreCore/Controllers/ProductsController.cs` (created in Phase 1)

**Changes**:
1. Add `using System.Threading.Tasks;` if not present
2. Change action signature: `public ActionResult Products()` → `public async Task<ActionResult> Products()`
3. Change service call: `var products = _service.GetProducts();` → `var products = await _service.GetProductsAsync();`

**Acceptance Criteria**:
- [ ] Action method is `async Task<ActionResult>`
- [ ] Uses `await _service.GetProductsAsync()`
- [ ] Returns same view with same model data
- [ ] `/Home/Products` route still returns correct product listing

---

### T214 — Convert StoresController action to async

**[Plan:2.3] | Complexity: Medium | Dependencies: T212**

**Description**: Update the `StoresController.Stores()` action to be async, awaiting the service call. This completes the async chain from controller → service → EF Core for the Stores domain.

**Files to modify**:
- `src/eShopLite.StoreCore/Controllers/StoresController.cs` (created in Phase 1)

**Changes**:
1. Add `using System.Threading.Tasks;` if not present
2. Change action signature: `public ActionResult Stores()` → `public async Task<ActionResult> Stores()`
3. Change service call: `var stores = _service.GetStores();` → `var stores = await _service.GetStoresAsync();`

**Acceptance Criteria**:
- [ ] Action method is `async Task<ActionResult>`
- [ ] Uses `await _service.GetStoresAsync()`
- [ ] Returns same view with same model data
- [ ] `/Home/Stores` route still returns correct store listing

---

### T215 — Verify clean build — all data access is async

**[Plan:2.3] | Complexity: Low | Dependencies: T213, T214**

**Description**: Run a full project build and audit all service files to confirm no synchronous `.ToList()` data access calls remain and all controller actions are async.

**Verification steps**:
```bash
dotnet build src/eShopLite.StoreCore/eShopLite.StoreCore.csproj
grep -rn "\.ToList()" src/eShopLite.StoreCore/Services/ --include="*.cs"
grep -rn "public ActionResult" src/eShopLite.StoreCore/Controllers/ --include="*.cs" | grep -v "async"
```

**Acceptance Criteria**:
- [ ] `dotnet build` succeeds with zero errors and zero async-related warnings
- [ ] Zero `.ToList()` calls in any service file (all replaced with `.ToListAsync()`)
- [ ] All data-accessing controller actions are `async Task<ActionResult>`
- [ ] No CS1998 warnings ("async method lacks await operators")

---

## Phase 2 Build Gate

### T216 — Phase 2 final verification and build gate

**[Plan:2.1, 2.2, 2.3] | Complexity: Low | Dependencies: T203, T207, T215**

**Description**: Final comprehensive verification that all Phase 2 objectives are achieved. Build the project and manually verify all three routes work correctly.

**Verification steps**:
```bash
# Build
dotnet build src/eShopLite.StoreCore/eShopLite.StoreCore.csproj

# Verify no legacy dependencies
grep -ri "Newtonsoft" src/eShopLite.StoreCore/ --include="*.cs" --include="*.csproj"
grep -ri "SystemWebAdapters\|System\.Web" src/eShopLite.StoreCore/ --include="*.cs" --include="*.csproj"

# Run and verify routes
dotnet run --project src/eShopLite.StoreCore
# GET / → Home page loads
# GET /Home/Products → Product listing displays 9 products
# GET /Home/Stores → Store listing displays 9 stores
```

**Acceptance Criteria**:
- [ ] `dotnet build` succeeds with zero errors
- [ ] Zero Newtonsoft.Json references in codebase
- [ ] Zero SystemWebAdapters references in codebase
- [ ] All service methods are async
- [ ] All controller data-access actions are async
- [ ] `/` route returns HTTP 200 with home page
- [ ] `/Home/Products` returns HTTP 200 with 9 products
- [ ] `/Home/Stores` returns HTTP 200 with 9 stores
- [ ] Application startup completes without errors

---

## Phase 2 Task Summary

| Metric | Value |
|--------|-------|
| Total tasks | 17 (T200–T216) |
| Plan items covered | 2.1, 2.2, 2.3 |
| Requirements covered | REQ-003, REQ-004, REQ-011 |
| Parallelizable tasks | T200+T201, T208+T209+T210 |
| Files modified | ~12 files (models, services, controllers, csproj, Program.cs, DbContext) |
| Files created | 0 (all modifications to existing/Phase-1 files) |
| Estimated complexity | 8 Low, 4 Medium, 0 High |
| Build gates | 4 (T203, T207, T215, T216) |

## Phase 2 Dependency Graph

```
Phase 1 (complete)
    │
    ├─── Item 2.1: System.Text.Json ──────────────────────────────┐
    │    T200 [P] ─┐                                              │
    │    T201 [P] ─┤─── T202 ─── T203 ──────────────────────────┐ │
    │                                                             │ │
    ├─── Item 2.2: SystemWebAdapters removal ─────────────────────┤ │
    │    T204 ────── T205 ─── T206 ─── T207 ────────────────────┤ │
    │                                                             │ │
    └─── Item 2.3: Async conversion ──────────────────────────────┤ │
         T208 [P] ─┐                                              │ │
         T209 [P] ─┤─── T211 ─── T213 ──┐                        │ │
         T210 [P] ─┤─── T212 ─── T214 ──┤─── T215 ──────────────┘ │
                                                                    │
                                         T216 (final gate) ◄───────┘
```

---

# Phase 3: Code Quality, Observability & Test Foundation

**Phase ID**: Phase-3
**User Stories**: US3 — Code Quality & Observability, US4 — Test Foundation
**Requirements**: REQ-005 (Namespaces), REQ-007 (View models), REQ-008 (Health checks), REQ-009 (Structured logging), REQ-010 (Test project), REQ-012 (Single deployable)
**Success Criteria**: SC-004 (zero StoreFx refs), SC-005 (/health 200), SC-006 (tests pass), SC-007, SC-008
**Gate**: `dotnet build eShopLite.sln` succeeds, `dotnet test` passes, `/health` returns 200, zero `StoreFx` references, zero `ViewBag.Message` usage
**Task IDs**: T300–T399 (offset 300)
**Prerequisite**: Phase 2 complete (Newtonsoft.Json removed, SystemWebAdapters removed, async data access)

---

## Plan Item 3.1 — Unify Namespaces under eShopLite.StoreCore.*

### T300 — Rename namespace in Product model

**Title**: Change `Product.cs` namespace from `eShopLite.StoreFx.Models` to `eShopLite.StoreCore.Models`
**Plan**: [Plan:3.1]
**Priority**: P1
**Complexity**: Low
**Dependencies**: None (can start immediately)
**Parallelizable**: [P] — independent of T301

**Description**:
Update the namespace declaration in `Models/Product.cs` from `eShopLite.StoreFx.Models` to `eShopLite.StoreCore.Models`. After Phase 2, the `using Newtonsoft.Json;` will already be replaced with `using System.Text.Json.Serialization;`, so this task only touches the namespace line.

**Files to modify**:
- `src/eShopLite.StoreCore/Models/Product.cs`

**Acceptance criteria**:
- [ ] Namespace declaration reads `namespace eShopLite.StoreCore.Models`
- [ ] No `StoreFx` references remain in file
- [ ] File compiles without errors

---

### T301 — Rename namespace in StoreInfo model

**Title**: Change `StoreInfo.cs` namespace from `eShopLite.StoreFx.Models` to `eShopLite.StoreCore.Models`
**Plan**: [Plan:3.1]
**Priority**: P1
**Complexity**: Low
**Dependencies**: None (can start immediately)
**Parallelizable**: [P] — independent of T300

**Description**:
Update the namespace declaration in `Models/StoreInfo.cs` from `eShopLite.StoreFx.Models` to `eShopLite.StoreCore.Models`.

**Files to modify**:
- `src/eShopLite.StoreCore/Models/StoreInfo.cs`

**Acceptance criteria**:
- [ ] Namespace declaration reads `namespace eShopLite.StoreCore.Models`
- [ ] No `StoreFx` references remain in file
- [ ] File compiles without errors

---

### T302 — Rename namespace in HomeController

**Title**: Change `HomeController.cs` namespace from `eShopLite.StoreFx.Controllers` to `eShopLite.StoreCore.Controllers`
**Plan**: [Plan:3.1]
**Priority**: P1
**Complexity**: Low
**Dependencies**: None (can start immediately)
**Parallelizable**: [P] — independent of T300, T301

**Description**:
Update the namespace declaration in `Controllers/HomeController.cs` from `eShopLite.StoreFx.Controllers` to `eShopLite.StoreCore.Controllers`. After Phase 1, HomeController will only contain the `Index()` action. The new `ProductsController` and `StoresController` created in Phase 1 should already use `eShopLite.StoreCore.Controllers`; verify and fix if needed.

**Files to modify**:
- `src/eShopLite.StoreCore/Controllers/HomeController.cs`

**Acceptance criteria**:
- [ ] Namespace declaration reads `namespace eShopLite.StoreCore.Controllers`
- [ ] No `StoreFx` references remain in file
- [ ] File compiles without errors

---

### T303 — Update using directives across the codebase for StoreFx → StoreCore

**Title**: Replace all `using eShopLite.StoreFx.*` statements with `using eShopLite.StoreCore.*`
**Plan**: [Plan:3.1]
**Priority**: P1
**Complexity**: Medium
**Dependencies**: T300, T301, T302 (namespace declarations must be renamed first)

**Description**:
Perform a codebase-wide sweep to replace every `using eShopLite.StoreFx.Models` with `using eShopLite.StoreCore.Models` and every `using eShopLite.StoreFx.Controllers` with `using eShopLite.StoreCore.Controllers`. This includes:

- `Data/StoreDbContext.cs` — `using eShopLite.StoreFx.Models` → `using eShopLite.StoreCore.Models`
- `Services/StoreService.cs` (if still present) — `using eShopLite.StoreFx.Models` → `using eShopLite.StoreCore.Models`
- Any Phase 1/2 files (ProductService.cs, StoreLocationService.cs) that may reference `StoreFx`
- Controller files that import models

> **Tip**: Run `grep -r "StoreFx" src/` to find all remaining references after T300–T302.

**Files to modify**:
- `src/eShopLite.StoreCore/Data/StoreDbContext.cs`
- `src/eShopLite.StoreCore/Services/StoreService.cs` (if present)
- `src/eShopLite.StoreCore/Services/ProductService.cs` (if has StoreFx ref)
- `src/eShopLite.StoreCore/Services/StoreLocationService.cs` (if has StoreFx ref)
- Any other `.cs` file with `StoreFx` references

**Acceptance criteria**:
- [ ] Zero occurrences of `eShopLite.StoreFx` in any `.cs` file under `src/`
- [ ] `dotnet build` succeeds after all using changes
- [ ] No broken type references

---

### T304 — Update @using directives in Razor views

**Title**: Replace `@using eShopLite.StoreFx.Models` in all `.cshtml` files
**Plan**: [Plan:3.1]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T300, T301 (model namespaces must be renamed first)

**Description**:
Update all Razor view files that reference `eShopLite.StoreFx.Models`:

- `Views/Home/Products.cshtml` (or `Views/Products/Products.cshtml` after Phase 1 move): change `@using eShopLite.StoreFx.Models` → `@using eShopLite.StoreCore.Models`
- `Views/Home/Stores.cshtml` (or `Views/Stores/Stores.cshtml` after Phase 1 move): change `@using eShopLite.StoreFx.Models` → `@using eShopLite.StoreCore.Models`
- `Views/_ViewImports.cshtml`: already uses `@using eShopLite.StoreCore` — verify no `StoreFx` reference exists

**Files to modify**:
- `src/eShopLite.StoreCore/Views/Products/Products.cshtml` (or `Views/Home/Products.cshtml` if not yet moved)
- `src/eShopLite.StoreCore/Views/Stores/Stores.cshtml` (or `Views/Home/Stores.cshtml` if not yet moved)
- `src/eShopLite.StoreCore/Views/_ViewImports.cshtml` (verify only)

**Acceptance criteria**:
- [ ] Zero occurrences of `StoreFx` in any `.cshtml` file under `src/`
- [ ] Views render correctly with updated namespaces
- [ ] Build succeeds

---

### T305 — Verify zero StoreFx references — build gate

**Title**: Run full-codebase scan and build to confirm namespace unification complete
**Plan**: [Plan:3.1]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T303, T304 (all namespace changes must be applied)

**Description**:
Run `grep -r "StoreFx" src/` to confirm zero matches. Then run `dotnet build src/eShopLite.StoreCore/eShopLite.StoreCore.csproj` to verify compilation. This is the quality gate for plan item 3.1.

> **Important**: All T300–T304 changes SHOULD be committed as a single atomic commit to avoid partial namespace inconsistencies.

**Files to modify**: None (verification only)

**Acceptance criteria**:
- [ ] `grep -r "StoreFx" src/` returns zero matches (SC-004)
- [ ] `dotnet build` succeeds with zero errors
- [ ] Application starts and all routes (`/`, `/Home/Products`, `/Home/Stores`) return correct content

---

## Plan Item 3.2 — Replace ViewBag with Strongly-Typed View Models

### T306 — Create ProductsViewModel

**Title**: Create `ProductsViewModel` class for the Products view
**Plan**: [Plan:3.2]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T300 (model namespace must be unified first)
**Parallelizable**: [P] — independent of T307

**Description**:
Create `Models/ViewModels/ProductsViewModel.cs` with:
- `IEnumerable<Product> Products` property
- `string Message` property
- `string Title` property (optional, for ViewBag.Title replacement)

The view model replaces the pattern where the controller passes `IEnumerable<Product>` as the model and sets `ViewBag.Message` separately.

**Files to create**:
- `src/eShopLite.StoreCore/Models/ViewModels/ProductsViewModel.cs`

**Acceptance criteria**:
- [ ] File exists at `Models/ViewModels/ProductsViewModel.cs`
- [ ] Class is in namespace `eShopLite.StoreCore.Models.ViewModels`
- [ ] Contains `IEnumerable<Product> Products` property (initialized to empty collection)
- [ ] Contains `string Message` property
- [ ] Contains `string Title` property
- [ ] File compiles without errors

---

### T307 — Create StoresViewModel

**Title**: Create `StoresViewModel` class for the Stores view
**Plan**: [Plan:3.2]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T301 (model namespace must be unified first)
**Parallelizable**: [P] — independent of T306

**Description**:
Create `Models/ViewModels/StoresViewModel.cs` with:
- `IEnumerable<StoreInfo> Stores` property
- `string Message` property
- `string Title` property

**Files to create**:
- `src/eShopLite.StoreCore/Models/ViewModels/StoresViewModel.cs`

**Acceptance criteria**:
- [ ] File exists at `Models/ViewModels/StoresViewModel.cs`
- [ ] Class is in namespace `eShopLite.StoreCore.Models.ViewModels`
- [ ] Contains `IEnumerable<StoreInfo> Stores` property (initialized to empty collection)
- [ ] Contains `string Message` property
- [ ] Contains `string Title` property
- [ ] File compiles without errors

---

### T308 — Update ProductsController to use ProductsViewModel

**Title**: Pass `ProductsViewModel` instead of raw model + ViewBag in Products action
**Plan**: [Plan:3.2]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T306 (ProductsViewModel must exist)

**Description**:
Modify the `Products()` action in `ProductsController.cs` (created in Phase 1) to:
1. Create a `ProductsViewModel` instance
2. Populate `Products` from the service call
3. Set `Message` to `"This component demonstrates showing products data"`
4. Set `Title` to `"Products"`
5. Return `View(viewModel)` instead of `View(products)` + `ViewBag.Message`
6. Remove all `ViewBag.Message` assignments

**Files to modify**:
- `src/eShopLite.StoreCore/Controllers/ProductsController.cs`

**Acceptance criteria**:
- [ ] `Products()` returns `View(ProductsViewModel)`
- [ ] No `ViewBag.Message` assignment in the action
- [ ] `using eShopLite.StoreCore.Models.ViewModels;` added
- [ ] File compiles without errors

---

### T309 — Update StoresController to use StoresViewModel

**Title**: Pass `StoresViewModel` instead of raw model + ViewBag in Stores action
**Plan**: [Plan:3.2]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T307 (StoresViewModel must exist)
**Parallelizable**: [P] — independent of T308

**Description**:
Modify the `Stores()` action in `StoresController.cs` (created in Phase 1) to:
1. Create a `StoresViewModel` instance
2. Populate `Stores` from the service call
3. Set `Message` to `"This component demonstrates showing stores data"`
4. Set `Title` to `"Stores"`
5. Return `View(viewModel)` instead of `View(stores)` + `ViewBag.Message`
6. Remove all `ViewBag.Message` assignments

**Files to modify**:
- `src/eShopLite.StoreCore/Controllers/StoresController.cs`

**Acceptance criteria**:
- [ ] `Stores()` returns `View(StoresViewModel)`
- [ ] No `ViewBag.Message` assignment in the action
- [ ] `using eShopLite.StoreCore.Models.ViewModels;` added
- [ ] File compiles without errors

---

### T310 — Update Products.cshtml to use ProductsViewModel

**Title**: Refactor Products view to use strongly-typed `ProductsViewModel`
**Plan**: [Plan:3.2]
**Priority**: P1
**Complexity**: Medium
**Dependencies**: T308 (controller must pass the view model)

**Description**:
Update `Products.cshtml` to:
1. Change `@model IEnumerable<Product>` → `@model eShopLite.StoreCore.Models.ViewModels.ProductsViewModel`
2. Replace `@ViewBag.Title` → `@Model.Title` (or keep ViewBag.Title for `<title>` in layout, but use `@Model.Title` in the `<h2>`)
3. Replace `@ViewBag.Message` → `@Model.Message`
4. Replace `var products = Model;` → `var products = Model.Products;`
5. Update the `@using` directive at the top if needed
6. Remove the `@using eShopLite.StoreFx.Models` directive (should already be gone from T304, but verify)

**Files to modify**:
- `src/eShopLite.StoreCore/Views/Products/Products.cshtml` (or `Views/Home/Products.cshtml`)

**Acceptance criteria**:
- [ ] `@model` directive references `ProductsViewModel`
- [ ] Zero `ViewBag.Message` references in the view
- [ ] Products table renders correctly with data from `Model.Products`
- [ ] Page title displays correctly
- [ ] No compilation warnings

---

### T311 — Update Stores.cshtml to use StoresViewModel

**Title**: Refactor Stores view to use strongly-typed `StoresViewModel`
**Plan**: [Plan:3.2]
**Priority**: P1
**Complexity**: Medium
**Dependencies**: T309 (controller must pass the view model)
**Parallelizable**: [P] — independent of T310

**Description**:
Update `Stores.cshtml` to:
1. Change `@model IEnumerable<StoreInfo>` → `@model eShopLite.StoreCore.Models.ViewModels.StoresViewModel`
2. Replace `@ViewBag.Title` → `@Model.Title` in the `<h2>`
3. Replace `@ViewBag.Message` → `@Model.Message`
4. Replace `var stores = Model;` → `var stores = Model.Stores;`
5. Update or remove the `@using eShopLite.StoreFx.Models` directive

**Files to modify**:
- `src/eShopLite.StoreCore/Views/Stores/Stores.cshtml` (or `Views/Home/Stores.cshtml`)

**Acceptance criteria**:
- [ ] `@model` directive references `StoresViewModel`
- [ ] Zero `ViewBag.Message` references in the view
- [ ] Stores table renders correctly with data from `Model.Stores`
- [ ] Page title displays correctly
- [ ] No compilation warnings

---

### T312 — Verify zero ViewBag.Message usage — quality gate

**Title**: Confirm all `ViewBag.Message` usage eliminated from controllers and views
**Plan**: [Plan:3.2]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T308, T309, T310, T311

**Description**:
Run `grep -r "ViewBag.Message" src/` to confirm zero matches in controllers and views. `ViewBag.Title` in `_Layout.cshtml` (used for `<title>`) is acceptable and not in scope for this task.

**Files to modify**: None (verification only)

**Acceptance criteria**:
- [ ] `grep -r "ViewBag.Message" src/` returns zero matches
- [ ] `dotnet build` succeeds
- [ ] Products and Stores pages render correctly with titles and messages

---

## Plan Item 3.3 — Add Structured Logging with ILogger\<T\>

### T313 — Add ILogger\<T\> to ProductsController

**Title**: Inject `ILogger<ProductsController>` and add log statements
**Plan**: [Plan:3.3]
**Priority**: P2
**Complexity**: Low
**Dependencies**: T308 (controller should be updated with view model first)
**Parallelizable**: [P] — independent of T314, T315, T316

**Description**:
Inject `ILogger<ProductsController>` via constructor injection in `ProductsController`. Add structured log statements:
- `LogInformation("Retrieving products for display")` at action entry
- `LogInformation("Retrieved {ProductCount} products", products.Count())` after data fetch

**Files to modify**:
- `src/eShopLite.StoreCore/Controllers/ProductsController.cs`

**Acceptance criteria**:
- [ ] Constructor accepts `ILogger<ProductsController>` parameter
- [ ] At least one `LogInformation` call with structured template in `Products()` action
- [ ] Log message includes product count with named placeholder (not string interpolation)
- [ ] File compiles without errors

---

### T314 — Add ILogger\<T\> to StoresController

**Title**: Inject `ILogger<StoresController>` and add log statements
**Plan**: [Plan:3.3]
**Priority**: P2
**Complexity**: Low
**Dependencies**: T309 (controller should be updated with view model first)
**Parallelizable**: [P] — independent of T313, T315, T316

**Description**:
Inject `ILogger<StoresController>` via constructor injection in `StoresController`. Add structured log statements:
- `LogInformation("Retrieving store locations for display")` at action entry
- `LogInformation("Retrieved {StoreCount} store locations", stores.Count())` after data fetch

**Files to modify**:
- `src/eShopLite.StoreCore/Controllers/StoresController.cs`

**Acceptance criteria**:
- [ ] Constructor accepts `ILogger<StoresController>` parameter
- [ ] At least one `LogInformation` call with structured template in `Stores()` action
- [ ] Log message includes store count with named placeholder
- [ ] File compiles without errors

---

### T315 — Add ILogger\<T\> to ProductService

**Title**: Inject `ILogger<ProductService>` and add log statements
**Plan**: [Plan:3.3]
**Priority**: P2
**Complexity**: Low
**Dependencies**: None (service exists from Phase 1)
**Parallelizable**: [P] — independent of T313, T314, T316

**Description**:
Inject `ILogger<ProductService>` via constructor injection in `ProductService`. Add structured log statement:
- `LogInformation("Fetching {Count} products from database", products.Count)` after data retrieval

**Files to modify**:
- `src/eShopLite.StoreCore/Services/ProductService.cs`

**Acceptance criteria**:
- [ ] Constructor accepts `ILogger<ProductService>` parameter
- [ ] At least one structured log call in `GetProductsAsync()` method
- [ ] File compiles without errors

---

### T316 — Add ILogger\<T\> to StoreLocationService

**Title**: Inject `ILogger<StoreLocationService>` and add log statements
**Plan**: [Plan:3.3]
**Priority**: P2
**Complexity**: Low
**Dependencies**: None (service exists from Phase 1)
**Parallelizable**: [P] — independent of T313, T314, T315

**Description**:
Inject `ILogger<StoreLocationService>` via constructor injection in `StoreLocationService`. Add structured log statement:
- `LogInformation("Fetching {Count} store locations from database", stores.Count)` after data retrieval

**Files to modify**:
- `src/eShopLite.StoreCore/Services/StoreLocationService.cs`

**Acceptance criteria**:
- [ ] Constructor accepts `ILogger<StoreLocationService>` parameter
- [ ] At least one structured log call in `GetStoresAsync()` method
- [ ] File compiles without errors

---

## Plan Item 3.4 — Add Health Check Endpoint

### T317 — Register health check services in Program.cs

**Title**: Add `AddHealthChecks()` to DI and map `/health` endpoint
**Plan**: [Plan:3.4]
**Priority**: P1
**Complexity**: Low
**Dependencies**: None (Phase 2 completion is the only prerequisite)

**Description**:
In `Program.cs`, add two changes:
1. After `builder.Services.AddControllersWithViews();`, add `builder.Services.AddHealthChecks();`
2. Before `app.Run();` (after `app.MapDefaultControllerRoute();`), add `app.MapHealthChecks("/health");`

Also add the required using directive: `using Microsoft.AspNetCore.Diagnostics.HealthChecks;` (may not be needed for basic health checks, but add `Microsoft.Extensions.Diagnostics.HealthChecks` reference if not already available via framework).

**Files to modify**:
- `src/eShopLite.StoreCore/Program.cs`

**Acceptance criteria**:
- [ ] `builder.Services.AddHealthChecks()` is called in service configuration
- [ ] `app.MapHealthChecks("/health")` is called in endpoint configuration
- [ ] `dotnet build` succeeds
- [ ] Running the app and requesting `GET /health` returns HTTP 200 with body `Healthy` (SC-005)

---

## Plan Item 3.5 — Add xUnit Test Project

### T318 — Create test project and add to solution

**Title**: Scaffold `eShopLite.StoreCore.Tests` xUnit project and add to solution
**Plan**: [Plan:3.5]
**Priority**: P1
**Complexity**: Medium
**Dependencies**: None (can run in parallel with 3.1–3.4 tasks, but logically depends on Phase 2 service interfaces)

**Description**:
Create the test project structure:
1. Create directory `tests/eShopLite.StoreCore.Tests/`
2. Create `eShopLite.StoreCore.Tests.csproj` targeting `net9.0` with packages:
   - `Microsoft.NET.Test.Sdk` (latest stable)
   - `xunit` (latest stable)
   - `xunit.runner.visualstudio` (latest stable)
   - `Moq` (latest stable 4.x)
   - `Microsoft.AspNetCore.Mvc.Testing` (9.0.x)
3. Add `<ProjectReference>` to `../../src/eShopLite.StoreCore/eShopLite.StoreCore.csproj`
4. Add the test project to `eShopLite.sln` via `dotnet sln add`

**Files to create**:
- `tests/eShopLite.StoreCore.Tests/eShopLite.StoreCore.Tests.csproj`

**Files to modify**:
- `eShopLite.sln` (via `dotnet sln add`)

**Acceptance criteria**:
- [ ] Project file exists with correct package references
- [ ] Project targets `net9.0`
- [ ] Project references `eShopLite.StoreCore.csproj`
- [ ] `dotnet sln list` shows the test project
- [ ] `dotnet build eShopLite.sln` succeeds

---

### T319 — Create ProductService unit tests

**Title**: Write unit tests for `ProductService.GetProductsAsync()`
**Plan**: [Plan:3.5]
**Priority**: P1
**Complexity**: Medium
**Dependencies**: T318 (test project must exist)
**Parallelizable**: [P] — independent of T320, T321, T322

**Description**:
Create `tests/eShopLite.StoreCore.Tests/Services/ProductServiceTests.cs` with test cases:
1. `GetProductsAsync_ReturnsAllProducts` — mock `IStoreDbContext` with seeded product data, verify all returned
2. `GetProductsAsync_EmptyDatabase_ReturnsEmptyCollection` — mock empty `DbSet<Product>`, verify empty enumerable (not null, not exception)
3. `Constructor_NullContext_ThrowsArgumentNullException` — verify constructor guard clause

Use Moq to mock `IStoreDbContext` and `DbSet<Product>`. Use `MockDbSetHelper` or inline mock setup for `DbSet` using `IQueryable` provider pattern.

**Files to create**:
- `tests/eShopLite.StoreCore.Tests/Services/ProductServiceTests.cs`

**Acceptance criteria**:
- [ ] At least 3 test methods exist
- [ ] Tests use Moq for mocking
- [ ] Empty collection test verifies non-null empty result
- [ ] `dotnet test` passes all tests in this file

---

### T320 — Create StoreLocationService unit tests

**Title**: Write unit tests for `StoreLocationService.GetStoresAsync()`
**Plan**: [Plan:3.5]
**Priority**: P1
**Complexity**: Medium
**Dependencies**: T318 (test project must exist)
**Parallelizable**: [P] — independent of T319, T321, T322

**Description**:
Create `tests/eShopLite.StoreCore.Tests/Services/StoreLocationServiceTests.cs` with test cases:
1. `GetStoresAsync_ReturnsAllStores` — mock `IStoreDbContext` with seeded store data, verify all returned
2. `GetStoresAsync_EmptyDatabase_ReturnsEmptyCollection` — mock empty `DbSet<StoreInfo>`, verify empty enumerable (not null)
3. `Constructor_NullContext_ThrowsArgumentNullException` — verify constructor guard clause

**Files to create**:
- `tests/eShopLite.StoreCore.Tests/Services/StoreLocationServiceTests.cs`

**Acceptance criteria**:
- [ ] At least 3 test methods exist
- [ ] Tests mirror ProductServiceTests structure for consistency
- [ ] `dotnet test` passes all tests in this file

---

### T321 — Create ProductsController unit tests

**Title**: Write unit tests for `ProductsController.Products()` action
**Plan**: [Plan:3.5]
**Priority**: P1
**Complexity**: Medium
**Dependencies**: T318, T308 (test project + controller view model changes must exist)
**Parallelizable**: [P] — independent of T319, T320, T322

**Description**:
Create `tests/eShopLite.StoreCore.Tests/Controllers/ProductsControllerTests.cs` with test cases:
1. `Products_ReturnsViewResult_WithProductsViewModel` — mock `IProductService`, verify `ViewResult` with `ProductsViewModel`
2. `Products_PopulatesViewModelWithProducts` — verify `ProductsViewModel.Products` matches service output
3. `Products_SetsMessageInViewModel` — verify `ProductsViewModel.Message` is populated
4. `Products_EmptyProducts_ReturnsViewWithEmptyCollection` — mock empty product list, verify view still returns (no exception)

Mock `IProductService` (and `ILogger<ProductsController>` with `NullLogger<T>` or Mock).

**Files to create**:
- `tests/eShopLite.StoreCore.Tests/Controllers/ProductsControllerTests.cs`

**Acceptance criteria**:
- [ ] At least 3 test methods exist
- [ ] Tests verify `ViewResult` type and model type
- [ ] Tests mock service layer, not database
- [ ] `dotnet test` passes all tests in this file

---

### T322 — Create StoresController unit tests

**Title**: Write unit tests for `StoresController.Stores()` action
**Plan**: [Plan:3.5]
**Priority**: P1
**Complexity**: Medium
**Dependencies**: T318, T309 (test project + controller view model changes must exist)
**Parallelizable**: [P] — independent of T319, T320, T321

**Description**:
Create `tests/eShopLite.StoreCore.Tests/Controllers/StoresControllerTests.cs` with test cases:
1. `Stores_ReturnsViewResult_WithStoresViewModel` — mock `IStoreLocationService`, verify `ViewResult` with `StoresViewModel`
2. `Stores_PopulatesViewModelWithStores` — verify `StoresViewModel.Stores` matches service output
3. `Stores_SetsMessageInViewModel` — verify `StoresViewModel.Message` is populated
4. `Stores_EmptyStores_ReturnsViewWithEmptyCollection` — mock empty store list, verify view still returns

**Files to create**:
- `tests/eShopLite.StoreCore.Tests/Controllers/StoresControllerTests.cs`

**Acceptance criteria**:
- [ ] At least 3 test methods exist
- [ ] Tests mirror ProductsControllerTests structure for consistency
- [ ] `dotnet test` passes all tests in this file

---

## Phase 3 Final Validation

### T323 — Phase 3 build and test gate

**Title**: Full solution build, test run, and manual verification
**Plan**: [Plan:3.1, Plan:3.2, Plan:3.3, Plan:3.4, Plan:3.5]
**Priority**: P1
**Complexity**: Low
**Dependencies**: T305, T312, T313–T316, T317, T319–T322 (all Phase 3 tasks)

**Description**:
Execute the Phase 3 gate checks:

```bash
# 1. Full solution build
dotnet build eShopLite.sln

# 2. Run all tests
dotnet test eShopLite.sln

# 3. Verify namespace unification (SC-004)
grep -r "StoreFx" src/
# Expected: zero matches

# 4. Verify ViewBag.Message elimination
grep -r "ViewBag.Message" src/
# Expected: zero matches

# 5. Start app and verify endpoints
dotnet run --project src/eShopLite.StoreCore
# GET / → 200 OK
# GET /Home/Products → 200 OK with products table
# GET /Home/Stores → 200 OK with stores table
# GET /health → 200 OK with "Healthy" (SC-005)
```

**Files to modify**: None (verification only)

**Acceptance criteria**:
- [ ] `dotnet build eShopLite.sln` — zero errors (REQ-012)
- [ ] `dotnet test eShopLite.sln` — all tests pass (SC-006)
- [ ] Zero `StoreFx` references in `src/` (SC-004)
- [ ] Zero `ViewBag.Message` references in `src/` (REQ-007)
- [ ] `/health` returns HTTP 200 (SC-005)
- [ ] All existing routes return correct content (REQ-002)
- [ ] Structured log output visible in console when running (REQ-009)

---

## Phase 3 Task Summary

| Task | Title | Plan | Complexity | Dependencies | Parallel |
|------|-------|------|------------|--------------|----------|
| T300 | Rename namespace in `Product.cs` | 3.1 | Low | — | [P] |
| T301 | Rename namespace in `StoreInfo.cs` | 3.1 | Low | — | [P] |
| T302 | Rename namespace in `HomeController.cs` | 3.1 | Low | — | [P] |
| T303 | Update using directives (StoreFx → StoreCore) | 3.1 | Medium | T300, T301, T302 | |
| T304 | Update @using in Razor views | 3.1 | Low | T300, T301 | |
| T305 | Verify zero StoreFx references (gate) | 3.1 | Low | T303, T304 | |
| T306 | Create `ProductsViewModel` | 3.2 | Low | T300 | [P] |
| T307 | Create `StoresViewModel` | 3.2 | Low | T301 | [P] |
| T308 | Update `ProductsController` for view model | 3.2 | Low | T306 | |
| T309 | Update `StoresController` for view model | 3.2 | Low | T307 | [P] |
| T310 | Update `Products.cshtml` for view model | 3.2 | Medium | T308 | |
| T311 | Update `Stores.cshtml` for view model | 3.2 | Medium | T309 | [P] |
| T312 | Verify zero ViewBag.Message (gate) | 3.2 | Low | T308–T311 | |
| T313 | Add `ILogger<ProductsController>` | 3.3 | Low | T308 | [P] |
| T314 | Add `ILogger<StoresController>` | 3.3 | Low | T309 | [P] |
| T315 | Add `ILogger<ProductService>` | 3.3 | Low | — | [P] |
| T316 | Add `ILogger<StoreLocationService>` | 3.3 | Low | — | [P] |
| T317 | Add health check endpoint | 3.4 | Low | — | |
| T318 | Create test project | 3.5 | Medium | — | |
| T319 | `ProductService` unit tests | 3.5 | Medium | T318 | [P] |
| T320 | `StoreLocationService` unit tests | 3.5 | Medium | T318 | [P] |
| T321 | `ProductsController` unit tests | 3.5 | Medium | T318, T308 | [P] |
| T322 | `StoresController` unit tests | 3.5 | Medium | T318, T309 | [P] |
| T323 | Phase 3 build and test gate | 3.1–3.5 | Low | All above | |

**Total tasks**: 24
**Critical path**: T300 → T306 → T308 → T310 → T312 → T323

## Phase 3 Dependency Graph

```
T300 ──┐
T301 ──┤
T302 ──┼──→ T303 ──→ T305 (namespace gate)
       │      │
       └──→ T304 ──┘
                          
T300 ──→ T306 ──→ T308 ──→ T310 ──┐
T301 ──→ T307 ──→ T309 ──→ T311 ──┼──→ T312 (ViewBag gate)
                                   │
T308 ──→ T313 (logging)           │
T309 ──→ T314 (logging)           │
         T315 (logging, parallel)  │
         T316 (logging, parallel)  │
                                   │
         T317 (health check, independent)
                                   │
         T318 ──→ T319 ──┐        │
                  T320 ──┤        │
         T308 ──→ T321 ──┤        │
         T309 ──→ T322 ──┘        │
                          │        │
                          └──→ T323 (final gate)
```

---

## Cross-Phase Requirement Traceability (Complete)

| Requirement | Description | Phase | Plan Items | Tasks |
|-------------|-------------|-------|------------|-------|
| REQ-001 | Separate Product/Store domains | Phase 1 | 1.1, 1.2 | T100–T110 |
| REQ-002 | Backward URL compatibility | Phase 1 | 1.2 | T105, T106, T107, T110, T114 |
| REQ-003 | Replace Newtonsoft.Json → System.Text.Json | Phase 2 | 2.1 | T200–T203 |
| REQ-004 | Convert to async/await | Phase 2 | 2.3 | T208–T215 |
| REQ-005 | Unify namespaces (eShopLite.StoreCore.*) | Phase 3 | 3.1 | T300–T305 |
| REQ-006 | Extract seed data | Phase 1 | 1.3 | T111–T113 |
| REQ-007 | Replace ViewBag → view models | Phase 3 | 3.2 | T306–T312 |
| REQ-008 | Health check endpoint | Phase 3 | 3.4 | T317 |
| REQ-009 | Structured logging (ILogger\<T\>) | Phase 3 | 3.3 | T313–T316 |
| REQ-010 | xUnit test project | Phase 3 | 3.5 | T318–T322 |
| REQ-011 | Evaluate/remove SystemWebAdapters | Phase 2 | 2.2 | T204–T207 |
| REQ-012 | Single deployable unit | All | All | All (constraint, verified at T114, T216, T323) |

## Gate Task Summary

| Gate | Task | Phase | Verifies |
|------|------|-------|----------|
| Phase 1 Build Gate | T114 | Phase 1 | Build, routes, domain separation |
| Phase 2 Build Gate | T216 | Phase 2 | Build, no legacy deps, async, routes |
| Phase 3 Build & Test Gate | T323 | Phase 3 | Build, tests, namespaces, ViewBag, health, logging |
