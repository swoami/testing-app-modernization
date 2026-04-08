using eShopLite.StoreCore.Models;

namespace eShopLite.StoreCore.Services
{
    public interface IStoreLocationService
    {
        Task<IEnumerable<StoreInfo>> GetStoresAsync();
    }
}
