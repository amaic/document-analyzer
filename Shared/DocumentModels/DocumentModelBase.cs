using System.Text.Json.Serialization;

namespace De.Amaic.Shared.DocumentModels
{
    [JsonConverter(typeof(DocumentModelConverter))]
    public abstract class DocumentModelBase
    {
        [JsonPropertyName("document_type")]
        public string DocumentType { get; set; } = string.Empty;

        [JsonPropertyName("document_identifier")]
        public Guid DocumentIdentifier { get; set; } = Guid.Empty;

        [JsonPropertyName("document_name")]
        public string DocumentName { get; set; } = string.Empty;

        public abstract string GetContent();

        public virtual Dictionary<string, object> GetPropertyValues()
        => new()
        {
            { "DocumentType", DocumentType },
            { "DocumentIdentifier", DocumentIdentifier }
        };
    }
}