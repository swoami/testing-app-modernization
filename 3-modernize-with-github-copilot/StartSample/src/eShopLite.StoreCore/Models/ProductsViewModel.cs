namespace eShopLite.StoreCore.Models
{
    public class ProductsViewModel
    {
        public string Message { get; set; } = string.Empty;
        public IEnumerable<Product> Products { get; set; } = Enumerable.Empty<Product>();
    }
}
