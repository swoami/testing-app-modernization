using eShopLite.StoreCore.Data;
using eShopLite.StoreCore.Models;
using Microsoft.EntityFrameworkCore;

namespace eShopLite.StoreCore.Services
{
    public class StoreLocationService : IStoreLocationService
    {
        private readonly IStoreDbContext _context;
        private readonly ILogger<StoreLocationService> _logger;

        public StoreLocationService(IStoreDbContext context, ILogger<StoreLocationService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IEnumerable<StoreInfo>> GetStoresAsync()
        {
            _logger.LogInformation("Retrieving all store locations");
            var stores = await _context.Stores.ToListAsync();
            _logger.LogInformation("Retrieved {StoreCount} store locations", stores.Count);
            return stores;
        }
    }
}
