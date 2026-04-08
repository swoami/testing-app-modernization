using eShopLite.StoreCore.Data;
using eShopLite.StoreCore.Models;
using Microsoft.EntityFrameworkCore;

namespace eShopLite.StoreCore.Services
{
    public class ProductService : IProductService
    {
        private readonly IStoreDbContext _context;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IStoreDbContext context, ILogger<ProductService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            _logger.LogInformation("Retrieving all products");
            var products = await _context.Products.ToListAsync();
            _logger.LogInformation("Retrieved {ProductCount} products", products.Count);
            return products;
        }
    }
}
