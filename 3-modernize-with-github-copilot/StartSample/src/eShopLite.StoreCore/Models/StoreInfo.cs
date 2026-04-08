using System.Text.Json.Serialization;

namespace eShopLite.StoreCore.Models
{
    public class StoreInfo
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public required string Name { get; set; }
        [JsonPropertyName("city")]
        public required string City { get; set; }
        [JsonPropertyName("state")]
        public required string State { get; set; }
        [JsonPropertyName("hours")]
        public required string Hours { get; set; }
    }
}
