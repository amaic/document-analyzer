using System.Text.Json.Serialization;

namespace De.Amaic.Shared.Dtos
{
    public class ModelDto
    {
        public string Id { get; set; } = string.Empty;
        public string Object { get; set; } = string.Empty;
        public int Created { get; set; }        
        [JsonPropertyName("owned_by")]
        public string OwnedBy { get; set; } = string.Empty;
  
    }
}