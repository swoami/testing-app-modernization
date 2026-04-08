using eShopLite.StoreCore.Data;
using eShopLite.StoreCore.Models;
using eShopLite.StoreCore.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace eShopLite.StoreCore.Tests;

public class StoreLocationServiceTests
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
    public async Task GetStoresAsync_ReturnsAllSeededStores()
    {
        using var context = CreateDbContext(nameof(GetStoresAsync_ReturnsAllSeededStores));
        var service = new StoreLocationService(context, NullLogger<StoreLocationService>.Instance);

        var stores = await service.GetStoresAsync();

        Assert.Equal(9, stores.Count());
    }

    [Fact]
    public async Task GetStoresAsync_ReturnsCorrectStoreData()
    {
        using var context = CreateDbContext(nameof(GetStoresAsync_ReturnsCorrectStoreData));
        var service = new StoreLocationService(context, NullLogger<StoreLocationService>.Instance);

        var stores = (await service.GetStoresAsync()).ToList();

        var first = stores.First(s => s.Id == 1);
        Assert.Equal("Outdoor Store", first.Name);
        Assert.Equal("Seattle", first.City);
        Assert.Equal("WA", first.State);
    }

    [Fact]
    public async Task GetStoresAsync_EmptyDatabase_ReturnsEmpty()
    {
        var options = new DbContextOptionsBuilder<StoreDbContext>()
            .UseInMemoryDatabase(databaseName: nameof(GetStoresAsync_EmptyDatabase_ReturnsEmpty))
            .Options;
        using var context = new StoreDbContext(options);
        var service = new StoreLocationService(context, NullLogger<StoreLocationService>.Instance);

        var stores = await service.GetStoresAsync();

        Assert.Empty(stores);
    }
}
