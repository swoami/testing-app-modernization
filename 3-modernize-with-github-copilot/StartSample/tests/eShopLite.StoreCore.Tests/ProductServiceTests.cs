using eShopLite.StoreCore.Data;
using eShopLite.StoreCore.Models;
using eShopLite.StoreCore.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace eShopLite.StoreCore.Tests;

public class ProductServiceTests
{
    private static StoreDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<StoreDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        var context = new StoreDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task GetProductsAsync_ReturnsAllSeededProducts()
    {
        using var context = CreateDbContext(nameof(GetProductsAsync_ReturnsAllSeededProducts));
        var service = new ProductService(context, NullLogger<ProductService>.Instance);

        var products = await service.GetProductsAsync();

        Assert.Equal(9, products.Count());
    }

    [Fact]
    public async Task GetProductsAsync_ReturnsCorrectProductData()
    {
        using var context = CreateDbContext(nameof(GetProductsAsync_ReturnsCorrectProductData));
        var service = new ProductService(context, NullLogger<ProductService>.Instance);

        var products = (await service.GetProductsAsync()).ToList();

        var first = products.First(p => p.Id == 1);
        Assert.Equal("Solar Powered Flashlight", first.Name);
        Assert.Equal(19.99m, first.Price);
    }

    [Fact]
    public async Task GetProductsAsync_EmptyDatabase_ReturnsEmpty()
    {
        var options = new DbContextOptionsBuilder<StoreDbContext>()
            .UseInMemoryDatabase(databaseName: nameof(GetProductsAsync_EmptyDatabase_ReturnsEmpty))
            .Options;
        using var context = new StoreDbContext(options);
        // Do NOT call EnsureCreated — no seed data
        var service = new ProductService(context, NullLogger<ProductService>.Instance);

        var products = await service.GetProductsAsync();

        Assert.Empty(products);
    }
}
