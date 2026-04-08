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

## Task Summary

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

## Dependency Graph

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

## Requirement Traceability

| Requirement | Tasks |
|-------------|-------|
| REQ-001 (Domain separation) | T100, T101, T102, T103, T104, T105, T106, T107, T108, T109 |
| REQ-002 (Backward compatibility) | T105, T106, T107, T110, T114 |
| REQ-006 (Seed data extraction) | T111, T112, T113 |
