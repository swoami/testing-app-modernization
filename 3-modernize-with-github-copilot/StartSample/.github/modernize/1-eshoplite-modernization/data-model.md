# Data Model: eShopLite Modernization

> Phase 1 output — entity definitions, relationships, and validation rules.

## Domain: Product Catalog

### Entity: Product

| Field | Type | Constraints | JSON Name | Notes |
|-------|------|-------------|-----------|-------|
| `Id` | `int` | Primary Key, auto-generated | `id` | EF Core convention |
| `Name` | `string` | Required, non-null | `name` | Product display name |
| `Description` | `string` | Required, non-null | `description` | Product detail text |
| `Price` | `decimal` | Required, >= 0 | `price` | USD price |
| `ImageUrl` | `string` | Required, non-null | `imageUrl` | Relative path to product image |

**Namespace**: `eShopLite.StoreCore.Models` (migrated from `eShopLite.StoreFx.Models`)
**Serialization**: `[JsonPropertyName]` attributes from `System.Text.Json.Serialization`
**Seed data**: 9 outdoor equipment products (IDs 1–9), configured in `ProductConfiguration`

---

## Domain: Store Locations

### Entity: StoreInfo

| Field | Type | Constraints | JSON Name | Notes |
|-------|------|-------------|-----------|-------|
| `Id` | `int` | Primary Key, auto-generated | `id` | EF Core convention |
| `Name` | `string` | Required, non-null | `name` | Store display name |
| `City` | `string` | Required, non-null | `city` | City location |
| `State` | `string` | Required, non-null | `state` | US state abbreviation |
| `Hours` | `string` | Required, non-null | `hours` | Operating hours text |

**Namespace**: `eShopLite.StoreCore.Models` (migrated from `eShopLite.StoreFx.Models`)
**Serialization**: `[JsonPropertyName]` attributes from `System.Text.Json.Serialization`
**Seed data**: 9 retail locations (IDs 1–9), configured in `StoreInfoConfiguration`

---

## View Models (New)

### ProductsViewModel

| Field | Type | Notes |
|-------|------|-------|
| `Products` | `IEnumerable<Product>` | Product collection from service |
| `Message` | `string` | Display message (replaces `ViewBag.Message`) |

**Namespace**: `eShopLite.StoreCore.Models.ViewModels`

### StoresViewModel

| Field | Type | Notes |
|-------|------|-------|
| `Stores` | `IEnumerable<StoreInfo>` | Store collection from service |
| `Message` | `string` | Display message (replaces `ViewBag.Message`) |

**Namespace**: `eShopLite.StoreCore.Models.ViewModels`

---

## EF Core Configuration

### StoreDbContext

**DbSets**:
- `DbSet<Product> Products`
- `DbSet<StoreInfo> Stores`

**Provider**: InMemory (`"StoreDatabase"`) — configurable per environment.

**Configuration approach (post-modernization)**:
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly);
}
```

### ProductConfiguration : IEntityTypeConfiguration\<Product\>

Encapsulates Product entity mapping and seed data (9 products).

### StoreInfoConfiguration : IEntityTypeConfiguration\<StoreInfo\>

Encapsulates StoreInfo entity mapping and seed data (9 stores).

---

## Relationships

```
Product Catalog Domain          Store Locations Domain
┌─────────────────┐            ┌─────────────────┐
│   Product        │            │   StoreInfo      │
│   (9 records)    │            │   (9 records)    │
└────────┬────────┘            └────────┬────────┘
         │                              │
    ProductService              StoreLocationService
    (IProductService)           (IStoreLocationService)
         │                              │
    ProductsController          StoresController
         │                              │
    Products.cshtml             Stores.cshtml
    (ProductsViewModel)         (StoresViewModel)
```

**Cross-domain coupling**: None after modernization. Each domain operates independently through the shared `StoreDbContext` (which is acceptable within a monolith). Service interfaces are domain-isolated.

## State Transitions

No state transitions apply. Both `Product` and `StoreInfo` are read-only reference data seeded at application startup. No write operations exist in the current scope.
