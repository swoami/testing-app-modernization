namespace eShopLite.StoreCore.Models
{
    public class StoresViewModel
    {
        public string Message { get; set; } = string.Empty;
        public IEnumerable<StoreInfo> Stores { get; set; } = Enumerable.Empty<StoreInfo>();
    }
}
