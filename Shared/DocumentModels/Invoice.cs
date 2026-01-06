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
            { "Invoice_InvoiceDate", InvoiceDate },
            { "Invoice_InvoiceNumber", InvoiceNumber },
            { "Invoice_CustomerNumber", CustomerNumber },
            { "Invoice_Issuer", Issuer },
            { "Invoice_Recipient", Recipient },
            { "Invoice_Items", Items.Select(item => new {
                item.Position,
                item.Description,
                item.Quantity,
                item.UnitPrice,
                item.Total
            }).ToArray() },
            { "Invoice_NetPrice", NetPrice },
            { "Invoice_GrossPrice", GrossPrice },
            { "Invoice_Vat", Vat },
            { "Invoice_Currency", Currency }
        })
        .ToDictionary(x => x.Key, x => x.Value);
    }
}