using eShopLite.StoreCore.Controllers;
using eShopLite.StoreCore.Models;
using eShopLite.StoreCore.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace eShopLite.StoreCore.Tests;

public class StoresControllerTests
{
    private class FakeStoreLocationService : IStoreLocationService
    {
        private readonly IEnumerable<StoreInfo> _stores;

        public FakeStoreLocationService(IEnumerable<StoreInfo> stores)
        {
            _stores = stores;
        }

        public Task<IEnumerable<StoreInfo>> GetStoresAsync() => Task.FromResult(_stores);
    }

    [Fact]
    public async Task Stores_ReturnsViewWithStoresViewModel()
    {
        var testStores = new List<StoreInfo>
        {
            new StoreInfo { Id = 1, Name = "Test Store", City = "Test City", State = "TS", Hours = "9-5" }
        };
        var controller = new StoresController(
            new FakeStoreLocationService(testStores),
            NullLogger<StoresController>.Instance);

        var result = await controller.Stores();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<StoresViewModel>(viewResult.Model);
        Assert.Single(model.Stores);
        Assert.Equal("This component demonstrates showing stores data", model.Message);
    }

    [Fact]
    public async Task Stores_EmptyList_ReturnsEmptyViewModel()
    {
        var controller = new StoresController(
            new FakeStoreLocationService(Enumerable.Empty<StoreInfo>()),
            NullLogger<StoresController>.Instance);

        var result = await controller.Stores();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<StoresViewModel>(viewResult.Model);
        Assert.Empty(model.Stores);
    }
}
