using System.Text.Json.Serialization;

namespace De.Amaic.Shared.DocumentModels
{
    [JsonConverter(typeof(DocumentModelConverter))]
    public class DocumentModelBase
    {
        [JsonPropertyName("document_type")]
        public string DocumentType { get; set; } = string.Empty;

        [JsonPropertyName("document_identifier")]
        public string DocumentIdentifier { get; set; } = string.Empty;
    }
}