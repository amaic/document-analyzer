using System.Text.Json.Serialization;

namespace De.Amaic.Shared.DocumentModels
{
    public class Invoice : DocumentModelBase
    {
        [JsonPropertyName("invoice_date")]
        public DateTimeOffset InvoiceDate { get; set; }
        [JsonPropertyName("invoice_number")]
        public string InvoiceNumber { get; set; } = string.Empty;
        [JsonPropertyName("customer_number")]
        public string CustomerNumber { get; set; } = string.Empty;
        [JsonPropertyName("issuer")]
        public string Issuer { get; set; } = string.Empty;
        [JsonPropertyName("recipient")]
        public string Recipient { get; set; } = string.Empty;
        [JsonPropertyName("items")]
        public InvoiceItem[] Items { get; set; } = [];
        [JsonPropertyName("net_price")]
        public decimal NetPrice { get; set; }
        [JsonPropertyName("gross_price")]
        public decimal GrossPrice { get; set; }
        [JsonPropertyName("vat")]
        public decimal Vat { get; set; }
        [JsonPropertyName("currency")]
        public string Currency { get; set; } = string.Empty;

    }
}