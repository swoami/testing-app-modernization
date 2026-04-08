# API Contracts: eShopLite Service Interfaces

> Phase 1 output — internal service contracts (in-process, not HTTP APIs).

Since eShopLite is a monolithic MVC application with no external API layer, the "contracts" are the **internal service interfaces** that define domain boundaries within the application.

## Product Catalog Domain

### IProductService

```csharp
namespace eShopLite.StoreCore.Services;

public interface IProductService
{
    Task<IEnumerable<Product>> GetProductsAsync();
}
```

**Implementation**: `ProductService`
**Dependencies**: `IStoreDbContext` (constructor injection)
**Consumer**: `ProductsController`

#### GetProductsAsync

- **Returns**: All products from the database  
- **Empty case**: Returns empty `IEnumerable<Product>` (never null, never throws)  
- **Expected result set**: 9 products (from seed data)

---

## Store Locations Domain

### IStoreLocationService

```csharp
namespace eShopLite.StoreCore.Services;

public interface IStoreLocationService
{
    Task<IEnumerable<StoreInfo>> GetStoresAsync();
}
```

**Implementation**: `StoreLocationService`
**Dependencies**: `IStoreDbContext` (constructor injection)
**Consumer**: `StoresController`

#### GetStoresAsync

- **Returns**: All store locations from the database  
- **Empty case**: Returns empty `IEnumerable<StoreInfo>` (never null, never throws)  
- **Expected result set**: 9 stores (from seed data)

---

## Controller Routes (Backward-Compatible)

### HomeController

| Action | HTTP | Route | Returns | View Model |
|--------|------|-------|---------|------------|
| `Index` | GET | `/` or `/Home/Index` | `ViewResult` | None |

### ProductsController

| Action | HTTP | Route | Returns | View Model |
|--------|------|-------|---------|------------|
| `Products` | GET | `/Home/Products` | `ViewResult` | `ProductsViewModel` |

### StoresController

| Action | HTTP | Route | Returns | View Model |
|--------|------|-------|---------|------------|
| `Stores` | GET | `/Home/Stores` | `ViewResult` | `StoresViewModel` |

**Route strategy**: Use `[Route("Home")]` attribute on `ProductsController` and `StoresController` to maintain `/Home/Products` and `/Home/Stores` URLs after controller splitting.

---

## DI Registration Contract

```csharp
// Program.cs — post-modernization DI registrations
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IStoreLocationService, StoreLocationService>();
builder.Services.AddScoped<IStoreDbContext>(provider => provider.GetRequiredService<StoreDbContext>());
```

---

## Health Check Contract

| Endpoint | HTTP | Expected Response | Status Code |
|----------|------|-------------------|-------------|
| `/health` | GET | `Healthy` | 200 |
