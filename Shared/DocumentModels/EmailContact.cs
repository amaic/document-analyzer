using System.Text.Json.Serialization;

namespace De.Amaic.Shared.DocumentModels
{
    public class EmailContact
    {
        [JsonPropertyName("displayname")]
        public string? Displayname { get; set; }
        [JsonPropertyName("email_address")]
        public string EmailAddress { get; set; } = string.Empty;
    }
}