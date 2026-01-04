using System.Text.Json.Serialization;

namespace De.Amaic.Shared.DocumentModels
{
    public class Email : DocumentModelBase
    {
        [JsonPropertyName("datetime")]
        public DateTimeOffset DateTime { get; set; }
        [JsonPropertyName("from")]
        public Contact From { get; set; } = new Contact();
        [JsonPropertyName("to")]
        public Contact To { get; set; } = new Contact();
        [JsonPropertyName("subject")]
        public string Subject { get; set; } = string.Empty;
        [JsonPropertyName("keywords")]
        public List<string> Keywords { get; set; } = [];
    }
}
