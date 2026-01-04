using System.Text.Json.Serialization;

namespace De.Amaic.Shared.DocumentModels
{
    public class Others : DocumentModelBase
    {
        [JsonPropertyName("summary")]
        public string Summary { get; set; } = string.Empty;
        [JsonPropertyName("keywords")]
        public string[] Keywords { get; set; } = [];

    }
}