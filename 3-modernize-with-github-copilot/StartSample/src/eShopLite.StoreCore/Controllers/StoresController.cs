using eShopLite.StoreCore.Models;
using eShopLite.StoreCore.Services;
using Microsoft.AspNetCore.Mvc;

namespace eShopLite.StoreCore.Controllers
{
    [Route("Home")]
    public class StoresController : Controller
    {
        private readonly IStoreLocationService _storeLocationService;
        private readonly ILogger<StoresController> _logger;

        public StoresController(IStoreLocationService storeLocationService, ILogger<StoresController> logger)
        {
            _storeLocationService = storeLocationService ?? throw new ArgumentNullException(nameof(storeLocationService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet("Stores")]
        public async Task<ActionResult> Stores()
        {
            _logger.LogInformation("Loading stores page");

            var stores = await _storeLocationService.GetStoresAsync();

            var viewModel = new StoresViewModel
            {
                Message = "This component demonstrates showing stores data",
                Stores = stores
            };

            _logger.LogInformation("Loaded {StoreCount} stores", viewModel.Stores.Count());

            return View(viewModel);
        }
    }
}
