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

## Task Dependency Graph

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

**Legend**: `[P]` = parallelizable with other `[P]` tasks in same group

---

## Summary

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
