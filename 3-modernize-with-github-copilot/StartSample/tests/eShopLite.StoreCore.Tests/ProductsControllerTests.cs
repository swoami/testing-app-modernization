using eShopLite.StoreCore.Controllers;
using eShopLite.StoreCore.Models;
using eShopLite.StoreCore.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace eShopLite.StoreCore.Tests;

public class ProductsControllerTests
{
    private class FakeProductService : IProductService
    {
        private readonly IEnumerable<Product> _products;

        public FakeProductService(IEnumerable<Product> products)
        {
            _products = products;
        }

        public Task<IEnumerable<Product>> GetProductsAsync() => Task.FromResult(_products);
    }

    [Fact]
    public async Task Products_ReturnsViewWithProductsViewModel()
    {
        var testProducts = new List<Product>
        {
            new Product { Id = 1, Name = "Test Product", Description = "Test", Price = 9.99m, ImageUrl = "test.png" }
        };
        var controller = new ProductsController(
            new FakeProductService(testProducts),
            NullLogger<ProductsController>.Instance);

        var result = await controller.Products();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ProductsViewModel>(viewResult.Model);
        Assert.Single(model.Products);
        Assert.Equal("This component demonstrates showing products data", model.Message);
    }

    [Fact]
    public async Task Products_EmptyList_ReturnsEmptyViewModel()
    {
        var controller = new ProductsController(
            new FakeProductService(Enumerable.Empty<Product>()),
            NullLogger<ProductsController>.Instance);

        var result = await controller.Products();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ProductsViewModel>(viewResult.Model);
        Assert.Empty(model.Products);
    }
}
