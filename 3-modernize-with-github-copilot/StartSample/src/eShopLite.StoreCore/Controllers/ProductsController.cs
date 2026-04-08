using eShopLite.StoreCore.Models;
using eShopLite.StoreCore.Services;
using Microsoft.AspNetCore.Mvc;

namespace eShopLite.StoreCore.Controllers
{
    [Route("Home")]
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductService productService, ILogger<ProductsController> logger)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet("Products")]
        public async Task<ActionResult> Products()
        {
            _logger.LogInformation("Loading products page");

            var products = await _productService.GetProductsAsync();

            var viewModel = new ProductsViewModel
            {
                Message = "This component demonstrates showing products data",
                Products = products
            };

            _logger.LogInformation("Loaded {ProductCount} products", viewModel.Products.Count());

            return View(viewModel);
        }
    }
}
