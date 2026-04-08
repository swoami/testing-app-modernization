# Quickstart: eShopLite Modernization — Developer Setup & Validation

> Use this checklist to verify each phase of the modernization is working correctly.

## Prerequisites

- .NET 9.0 SDK installed
- Visual Studio 2022 / VS Code with C# Dev Kit
- Git

## Build & Run Baseline (Before Any Changes)

```bash
cd src/eShopLite.StoreCore
dotnet build
dotnet run
```

**Verify**:
- [ ] Build succeeds with zero errors
- [ ] Navigate to `https://localhost:<port>/` — home page loads
- [ ] Navigate to `/Home/Products` — 9 products displayed in table
- [ ] Navigate to `/Home/Stores` — 9 store locations displayed in table

---

## Phase 1 Validation: Domain Separation

After completing Phase 1 work items:

```bash
dotnet build
dotnet run
```

**Verify**:
- [ ] Build succeeds with zero errors and zero warnings
- [ ] `/Home/Products` — products page works (now routed through `ProductsController`)
- [ ] `/Home/Stores` — stores page works (now routed through `StoresController`)
- [ ] `/` and `/Home/Index` — home page still works
- [ ] `IProductService` exists in `Services/` with only product operations
- [ ] `IStoreLocationService` exists in `Services/` with only store operations
- [ ] `HomeController` only has `Index()` method
- [ ] Seed data has been extracted from `OnModelCreating` into configuration classes

---

## Phase 2 Validation: Dependency Modernization

After completing Phase 2 work items:

```bash
dotnet build
dotnet run
```

**Verify**:
- [ ] Build succeeds — no `Newtonsoft.Json` references in `.csproj`
- [ ] `Product.cs` uses `[JsonPropertyName("id")]` (not `[JsonProperty("id")]`)
- [ ] `StoreInfo.cs` uses `[JsonPropertyName("id")]` (not `[JsonProperty("id")]`)
- [ ] No `using Newtonsoft.Json;` in any source file
- [ ] No `SystemWebAdapters` in `.csproj` or `Program.cs`
- [ ] Data access methods are async (`GetProductsAsync`, `GetStoresAsync`)
- [ ] Controller actions are `async Task<ActionResult>`
- [ ] `/Home/Products` and `/Home/Stores` still render correctly

---

## Phase 3 Validation: Code Quality & Testing

After completing Phase 3 work items:

```bash
# Build main project
dotnet build

# Run tests
cd tests/eShopLite.StoreCore.Tests
dotnet test

# Run whole solution
cd ../../
dotnet build eShopLite.sln
dotnet test eShopLite.sln
```

**Verify**:
- [ ] Zero `eShopLite.StoreFx` namespace references in any file
- [ ] All namespaces follow `eShopLite.StoreCore.*` pattern
- [ ] Views use `ProductsViewModel` / `StoresViewModel` (no `ViewBag.Message`)
- [ ] `ILogger<T>` injected in all controllers and services
- [ ] `/health` endpoint returns HTTP 200
- [ ] `dotnet test` — all tests pass
- [ ] Test project references: xunit, Moq, Microsoft.NET.Test.Sdk

---

## Full Regression Checklist

After all phases are complete, run this final validation:

| # | Check | Command / Action | Expected |
|---|-------|-----------------|----------|
| 1 | Clean build | `dotnet build eShopLite.sln` | 0 errors, 0 warnings |
| 2 | All tests pass | `dotnet test eShopLite.sln` | All green |
| 3 | Home page | Browse `/` | Renders home page |
| 4 | Products page | Browse `/Home/Products` | 9 products in table |
| 5 | Stores page | Browse `/Home/Stores` | 9 stores in table |
| 6 | Health check | `curl /health` | HTTP 200 "Healthy" |
| 7 | No Newtonsoft | `grep -r "Newtonsoft" src/` | Zero matches |
| 8 | No StoreFx | `grep -r "StoreFx" src/` | Zero matches |
| 9 | No ViewBag.Message | `grep -r "ViewBag.Message" src/` | Zero matches |
| 10 | No SystemWebAdapters | `grep -r "SystemWebAdapters" src/` | Zero matches |
