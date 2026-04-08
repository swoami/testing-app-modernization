using eShopLite.StoreCore.Models;

namespace eShopLite.StoreCore.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProductsAsync();
    }
}
