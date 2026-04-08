# Research: eShopLite Modernization

> Phase 0 output — resolves all technical unknowns before plan assembly.

## R-001: System.Text.Json Migration from Newtonsoft.Json

**Decision**: Replace `Newtonsoft.Json` `[JsonProperty]` attributes with `System.Text.Json` `[JsonPropertyName]` attributes.

**Rationale**: `System.Text.Json` is the built-in serializer in .NET 9.0, offers better performance (lower allocations, faster throughput), and eliminates the `Newtonsoft.Json` package dependency. The eShopLite models use simple property-name mapping only — no custom converters, polymorphic handling, or advanced Newtonsoft features are in use.

**Alternatives considered**:
- **Keep Newtonsoft.Json**: Rejected — adds unnecessary external dependency; no features are used that `System.Text.Json` cannot handle.
- **Remove all attributes and rely on `CamelCase` naming policy globally**: Viable but less explicit. Using `[JsonPropertyName]` per-property is clearer and matches the existing pattern.

**Migration steps**:
1. Replace `using Newtonsoft.Json;` → `using System.Text.Json.Serialization;`
2. Replace `[JsonProperty("name")]` → `[JsonPropertyName("name")]`
3. Remove `Newtonsoft.Json` from `.csproj`
4. Verify JSON output format is identical (camelCase property names preserved)

**Risk**: Low. Property names are identical, types are primitive. No custom converters needed.

---

## R-002: SystemWebAdapters Evaluation

**Decision**: Remove `Microsoft.AspNetCore.SystemWebAdapters.CoreServices` package.

**Rationale**: `SystemWebAdapters` provides compatibility shims for migrating from legacy ASP.NET Framework (`System.Web`) APIs to ASP.NET Core. The eShopLite codebase does **not** use any `System.Web` types — no `HttpContext.Current`, no `Session`, no `Request`/`Response` wrappers. The only usage is:
- `builder.Services.AddSystemWebAdapters()` in `Program.cs`
- `app.UseSystemWebAdapters()` in the middleware pipeline

These are no-op registrations when no `System.Web` features are consumed.

**Alternatives considered**:
- **Keep it for future compatibility**: Rejected — it adds middleware overhead with zero benefit. Re-adding it later is trivial if needed.

**Migration steps**:
1. Remove `builder.Services.AddSystemWebAdapters()` from `Program.cs`
2. Remove `app.UseSystemWebAdapters()` from `Program.cs`
3. Remove `<PackageReference Include="Microsoft.AspNetCore.SystemWebAdapters.CoreServices" ... />` from `.csproj`
4. Build and verify no compilation errors

**Risk**: Very low. No System.Web APIs are consumed anywhere in the codebase.

---

## R-003: Async/Await Pattern for EF Core Data Access

**Decision**: Convert synchronous `IEnumerable<T>` data access methods to async `Task<IEnumerable<T>>` using `await ToListAsync()`.

**Rationale**: EF Core operations are inherently I/O-bound. Synchronous calls like `.ToList()` block the thread while waiting for database results. Even with InMemory provider, establishing async patterns now ensures readiness for real database providers (SQL Server, PostgreSQL) where blocking would cause thread pool starvation under load.

**Alternatives considered**:
- **Return `IAsyncEnumerable<T>`**: Overkill for current use case (full list retrieval). Can be adopted later for streaming scenarios.
- **Keep synchronous**: Rejected — violates .NET async best practices and constitution Principle IV.

**Migration steps**:
1. Update `IProductService` / `IStoreLocationService` to return `Task<IEnumerable<T>>`
2. Update implementations to use `await _context.Products.ToListAsync()`
3. Update controller actions to be `async Task<ActionResult>`
4. Add `using Microsoft.EntityFrameworkCore;` for `ToListAsync`

**Risk**: Low. No complex async composition required. Each method is a single database call.

---

## R-004: Controller Splitting Strategy

**Decision**: Split `HomeController` into three controllers: `HomeController` (Index only), `ProductsController` (Products), `StoresController` (Stores).

**Rationale**: The current `HomeController` handles three unrelated concerns: home page, product catalog, and store locations. This violates Single Responsibility Principle and Domain-Driven Decomposition (Constitution Principle II). Splitting enables independent evolution of each domain.

**Alternatives considered**:
- **Use Areas**: Overkill for current application size. Areas add folder complexity with minimal benefit for 2-3 controllers.
- **Keep single controller with attribute routing**: Doesn't address the ISP violation in the service layer.

**Route preservation strategy**:
- `ProductsController` handles `/Home/Products` via `[Route("Home")]` attribute routing, maintaining backward compatibility per REQ-002
- `StoresController` handles `/Home/Stores` via `[Route("Home")]` attribute routing
- `HomeController` retains only `Index()` at `/` and `/Home/Index`

**Risk**: Low. Route attributes explicitly map URLs. Integration testing confirms no 404s.

---

## R-005: Service Interface Segregation

**Decision**: Split `IStoreService` into `IProductService` (with `GetProductsAsync`) and `IStoreLocationService` (with `GetStoresAsync`).

**Rationale**: `IStoreService` combines product and store operations — violating Interface Segregation Principle. Each domain should have its own service contract per Constitution Principle II.

**Implementation**:
- `IProductService` in `Services/IProductService.cs`
- `IStoreLocationService` in `Services/IStoreLocationService.cs`
- `ProductService` implements `IProductService`
- `StoreLocationService` implements `IStoreLocationService`
- DI registrations updated in `Program.cs`

**Risk**: Low. The existing implementation already separates the logic by method.

---

## R-006: Seed Data Extraction Pattern

**Decision**: Use `IEntityTypeConfiguration<T>` classes to separate seed data from `StoreDbContext.OnModelCreating`.

**Rationale**: EF Core's `IEntityTypeConfiguration<T>` is the standard pattern for separating entity configuration and seed data. It keeps `StoreDbContext` clean and makes seed data independently testable and maintainable.

**Alternatives considered**:
- **Separate seeding service with `DbContext.SaveChanges()`**: More flexible but loses EF Core migration integration. Seed data via `HasData` integrates into migration snapshots.
- **JSON seed files**: Over-engineered for 9+9 records. Can be adopted later when seed data grows.

**Implementation**:
- `Data/Configuration/ProductConfiguration.cs` implementing `IEntityTypeConfiguration<Product>`
- `Data/Configuration/StoreInfoConfiguration.cs` implementing `IEntityTypeConfiguration<StoreInfo>`
- `OnModelCreating` calls `modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly)`

**Risk**: Very low. Standard EF Core pattern.

---

## R-007: Health Check Implementation

**Decision**: Use ASP.NET Core built-in health checks with `AddHealthChecks()` and `MapHealthChecks("/health")`.

**Rationale**: ASP.NET Core includes a health check framework out of the box. No additional packages are needed for a basic health endpoint. Adding a DbContext health check validates database connectivity.

**Implementation**:
1. `builder.Services.AddHealthChecks()` in `Program.cs`
2. `app.MapHealthChecks("/health")` in endpoint configuration
3. Optionally add `.AddDbContextCheck<StoreDbContext>()` for database health

**Risk**: Very low. Built-in framework feature.

---

## R-008: Namespace Unification Strategy

**Decision**: Rename all `eShopLite.StoreFx.*` namespaces to `eShopLite.StoreCore.*` to match the project name.

**Rationale**: The project is named `eShopLite.StoreCore` but several files use `eShopLite.StoreFx` namespace (Controllers, Models). This inconsistency violates Constitution constraints and makes code navigation confusing.

**Affected files**:
- `Controllers/HomeController.cs`: `eShopLite.StoreFx.Controllers` → `eShopLite.StoreCore.Controllers`
- `Models/Product.cs`: `eShopLite.StoreFx.Models` → `eShopLite.StoreCore.Models`
- `Models/StoreInfo.cs`: `eShopLite.StoreFx.Models` → `eShopLite.StoreCore.Models`
- `Views/_ViewImports.cshtml`: update `@using` directive
- `Views/Home/Products.cshtml`: update `@using` directive
- `Views/Home/Stores.cshtml`: update `@using` directive
- All `using` statements referencing `eShopLite.StoreFx.*`

**Risk**: Medium. Must update all references atomically — Razor views, using statements, and DI registrations. A missed reference causes compilation failure. Mitigated by doing this in a single commit with build verification.

---

## R-009: View Model Pattern

**Decision**: Introduce `ProductsViewModel` and `StoresViewModel` to replace `ViewBag` usage.

**Rationale**: `ViewBag` is dynamically typed and not compile-time safe. Strongly-typed view models provide IntelliSense, refactoring safety, and clearer contracts between controllers and views.

**Implementation**:
- `Models/ViewModels/ProductsViewModel.cs` with `IEnumerable<Product> Products` and `string Message`
- `Models/ViewModels/StoresViewModel.cs` with `IEnumerable<StoreInfo> Stores` and `string Message`
- Controller actions populate view models instead of setting `ViewBag`
- Views declare `@model ProductsViewModel` / `@model StoresViewModel`

**Risk**: Low. Straightforward pattern replacement.

---

## R-010: Test Project Setup

**Decision**: Add `eShopLite.StoreCore.Tests` xUnit project with Moq for mocking.

**Rationale**: xUnit is the most widely used .NET test framework and integrates seamlessly with `dotnet test`. Moq provides lightweight mocking for interfaces (`IProductService`, `IStoreLocationService`, `IStoreDbContext`).

**Packages**:
- `xunit` (latest)
- `xunit.runner.visualstudio`
- `Microsoft.NET.Test.Sdk`
- `Moq`
- `Microsoft.AspNetCore.Mvc.Testing` (for integration tests)

**Test categories**:
1. **Unit tests**: Service methods with mocked `DbContext`
2. **Controller tests**: Action methods with mocked services
3. **Integration tests**: Full pipeline tests with `WebApplicationFactory`

**Risk**: Low. Standard .NET test project setup.

## Applied Guidelines

No technology-specific guidelines matched from `skills/guidelines/`. The existing guidelines (`struts-to-spring`, `spring-boot-scaffolding`) target Java/Spring migrations and are not applicable to this .NET modernization.
