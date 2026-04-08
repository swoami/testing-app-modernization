# eShopLite Knowledge Graph — Architecture Summary

Generated: 2026-04-08 | Source: Manual .NET Analysis

## System Overview

**eShopLite** is a monolithic ASP.NET Core MVC application (.NET 9.0) for an outdoor equipment e-commerce store. It manages two primary domains — Product Catalog and Store Locations — through a single controller, service, and shared database context.

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                     eShopLite.StoreCore                      │
│                    (ASP.NET Core MVC 9.0)                    │
├─────────────────────────────────────────────────────────────┤
│  PRESENTATION                                                │
│  ┌──────────┐ ┌──────────────┐ ┌────────────┐              │
│  │Index.cshtml│ │Products.cshtml│ │Stores.cshtml│             │
│  └──────────┘ └──────┬───────┘ └──────┬─────┘              │
│                      │                 │                     │
│  CONTROLLER          ▼                 ▼                     │
│  ┌───────────────────────────────────────┐                  │
│  │         HomeController                 │                  │
│  │  Index() | Products() | Stores()       │                  │
│  └──────────────────┬────────────────────┘                  │
│                     │ IStoreService                          │
│  SERVICE            ▼                                        │
│  ┌───────────────────────────────────────┐                  │
│  │           StoreService                 │                  │
│  │  GetProducts() | GetStores()           │                  │
│  └──────────────────┬────────────────────┘                  │
│                     │ IStoreDbContext                         │
│  DATA ACCESS        ▼                                        │
│  ┌───────────────────────────────────────┐                  │
│  │          StoreDbContext                 │                  │
│  │  DbSet<Product> | DbSet<StoreInfo>     │                  │
│  │  + Seed Data (9 products, 9 stores)    │                  │
│  └──────────────────┬────────────────────┘                  │
│                     │                                        │
│  MODEL              ▼                                        │
│  ┌─────────────┐  ┌──────────────┐                          │
│  │   Product    │  │  StoreInfo    │                          │
│  │ Id,Name,     │  │ Id,Name,     │                          │
│  │ Description, │  │ City,State,  │                          │
│  │ Price,       │  │ Hours        │                          │
│  │ ImageUrl     │  │              │                          │
│  └─────────────┘  └──────────────┘                          │
├─────────────────────────────────────────────────────────────┤
│  INFRASTRUCTURE                                              │
│  • EF Core 9.0 InMemory Provider                            │
│  • YARP Reverse Proxy → ProxyTo backend                     │
│  • SystemWebAdapters (legacy compat)                        │
│  • Bootstrap 5 + jQuery 3.7.1                               │
└─────────────────────────────────────────────────────────────┘
```

## Domain Boundaries

| Domain | Entities | Operations | Views |
|--------|----------|------------|-------|
| **Product Catalog** | `Product` | `GetProducts()` | Products.cshtml |
| **Store Locations** | `StoreInfo` | `GetStores()` | Stores.cshtml |
| **Shared Infrastructure** | — | DI, Routing, Proxy | _Layout.cshtml, Index.cshtml |

## Key Coupling Points

1. `HomeController` — handles both Product and Store routes (SRP violation)
2. `IStoreService` — combines Product and Store operations (ISP violation)
3. `StoreDbContext` — shared DbContext for both domains
4. `eShopLite.StoreFx.Models` — shared namespace for unrelated entities

## Identified Issues (10)

| ID | Severity | Category | Title |
|----|----------|----------|-------|
| ISSUE-001 | Medium | Dependency | Newtonsoft.Json should be System.Text.Json |
| ISSUE-002 | Medium | Architecture | Mixed namespace conventions (StoreFx vs StoreCore) |
| ISSUE-003 | High | Architecture | Single controller handles multiple domains |
| ISSUE-004 | High | Architecture | Service interface combines unrelated domains |
| ISSUE-005 | Medium | Data | Seed data embedded in DbContext |
| ISSUE-006 | Low | Data | In-memory database only |
| ISSUE-007 | Low | Presentation | ViewBag instead of strongly-typed view models |
| ISSUE-008 | Low | Dependency | SystemWebAdapters may be unnecessary |
| ISSUE-009 | Low | Quality | No async data access |
| ISSUE-010 | Low | Quality | No test project |

## Decomposition Roadmap

**Phase 1** — Monolith Cleanup: Namespace unification, interface segregation, controller splitting
**Phase 2** — Domain Isolation: Separate DbContexts, class library projects per domain
**Phase 3** — Service Extraction: Independent API services behind YARP gateway
