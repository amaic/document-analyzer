using System.Text.Json.Serialization;

namespace De.Amaic.Shared.DocumentModels
{
    public class InvoiceItem
    {
        [JsonPropertyName("position")]
        public string Position { get; set; } = string.Empty;
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
        [JsonPropertyName("quantity")]
        public decimal Quantity { get; set; }
        [JsonPropertyName("unit_price")]
        public decimal UnitPrice { get; set; }
        [JsonPropertyName("total")]
        public decimal Total { get; set; }
    }
}