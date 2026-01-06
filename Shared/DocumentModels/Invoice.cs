using System.Text.Json.Serialization;
using Microsoft.Extensions.VectorData;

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

        public static new IEnumerable<VectorStoreDataProperty> GetVectorStoreDataProperties()
        => [
            new VectorStoreDataProperty(InvoicePropertyName.InvoiceDate, typeof(string)) { IsIndexed = true },
            new VectorStoreDataProperty(InvoicePropertyName.InvoiceNumber, typeof(string)) { IsIndexed = true },
            new VectorStoreDataProperty(InvoicePropertyName.CustomerNumber, typeof(string)) { IsIndexed = true }
        ];

        public override string GetContent()
        => $"""
        This is an invoice (Number: {InvoiceNumber}, Date: {InvoiceDate:F})
        issued by {Issuer} to {Recipient}.
        The invoice contains {Items.Length} items with a total net price of {NetPrice} {Currency}, gross price of {GrossPrice} {Currency}, and VAT of {Vat} {Currency}.
        Invoice Items:
        {string.Join("\n", Items.Select(item => $"- Position {item.Position}: {item.Description}, Quantity: {item.Quantity}, Unit Price: {item.UnitPrice} {Currency}, Total: {item.Total} {Currency}"))}
        """;

        public override Dictionary<string, object> GetPropertyValues()
        => base.GetPropertyValues().Concat(new Dictionary<string, object>
        {
            { InvoicePropertyName.InvoiceDate, InvoiceDate.ToString("o") },
            { InvoicePropertyName.InvoiceNumber, InvoiceNumber },
            { InvoicePropertyName.CustomerNumber, CustomerNumber }
        })
        .ToDictionary(x => x.Key, x => x.Value);
    }

    public static class InvoicePropertyName
    {
        public const string InvoiceDate = "invoice_invoice_date";
        public const string InvoiceNumber = "invoice_invoice_number";
        public const string CustomerNumber = "invoice_customer_number";
    }

}