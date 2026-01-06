using System.Text.Json.Serialization;
using Microsoft.Extensions.VectorData;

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

        public static new IEnumerable<VectorStoreDataProperty> GetVectorStoreDataProperties()
        => [
            new VectorStoreDataProperty(MiscellaneousPropertyName.Keywords, typeof(string[])) { IsIndexed = true }
        ];

        public override Dictionary<string, object> GetPropertyValues()
        => base.GetPropertyValues().Concat(new Dictionary<string, object>
        {
            { MiscellaneousPropertyName.Keywords, Keywords.ToArray() }
        })
        .ToDictionary(x => x.Key, x => x.Value);
    }

    public static class MiscellaneousPropertyName
    {
        public const string Keywords = "miscellaneous_keywords";
    }
}