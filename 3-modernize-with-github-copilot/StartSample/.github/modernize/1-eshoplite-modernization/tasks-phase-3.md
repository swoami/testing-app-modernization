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

## Task Dependency Graph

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

## Summary Statistics

| Metric | Value |
|--------|-------|
| Total tasks | 24 (T300–T323) |
| Plan items covered | 3.1, 3.2, 3.3, 3.4, 3.5 |
| Requirements covered | REQ-005, REQ-007, REQ-008, REQ-009, REQ-010, REQ-012 |
| Files to create | 7 (2 view models, 1 test project, 4 test files) |
| Files to modify | ~15 (namespace + view model + logging + health check changes) |
| Parallelizable tasks | 14 (marked with [P]) |
| Critical path | T300 → T306 → T308 → T310 → T312 → T323 |
