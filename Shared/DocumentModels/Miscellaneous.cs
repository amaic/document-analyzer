using System.Text.Json.Serialization;

namespace De.Amaic.Shared.DocumentModels
{
    public class Miscellaneous : DocumentModelBase
    {
        [JsonPropertyName("summary")]
        public string Summary { get; set; } = string.Empty;
        [JsonPropertyName("keywords")]
        public string[] Keywords { get; set; } = [];

        public override string GetContent()
        => $"""
        This is a document of type {DocumentType} with the following summary:
        {Summary}
        Keywords associated with this document are: {string.Join(", ", Keywords)}.
        """;
    }
}