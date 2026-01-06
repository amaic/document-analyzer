using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.VectorData;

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

        public static IEnumerable<VectorStoreDataProperty> GetVectorStoreDataProperties()
        => [
            new VectorStoreDataProperty(DocumentModelBasePropertyName.DocumentType, typeof(string)) { IsIndexed = true },
            new VectorStoreDataProperty(DocumentModelBasePropertyName.DocumentIdentifier, typeof(string)) { IsIndexed = true },
            new VectorStoreDataProperty(DocumentModelBasePropertyName.DocumentName, typeof(string)) { IsIndexed = true },
            new VectorStoreDataProperty(DocumentModelBasePropertyName.DocumentContent, typeof(string)),
            new VectorStoreDataProperty(DocumentModelBasePropertyName.DocumentJson, typeof(string))
        ];

        public virtual Dictionary<string, object> GetPropertyValues()
        => new()
        {
            { DocumentModelBasePropertyName.DocumentType, DocumentType },
            { DocumentModelBasePropertyName.DocumentIdentifier, DocumentIdentifier.ToString() },
            { DocumentModelBasePropertyName.DocumentName, DocumentName },
            { DocumentModelBasePropertyName.DocumentContent, GetContent() },
            { DocumentModelBasePropertyName.DocumentJson, JsonSerializer.Serialize(this) }
        };
    }

    public static class DocumentModelBasePropertyName
    {
        public const string DocumentType = "document_type";
        public const string DocumentIdentifier = "document_identifier";
        public const string DocumentName = "document_name";
        public const string DocumentContent = "document_content";
        public const string DocumentJson = "document_json";
    }
}