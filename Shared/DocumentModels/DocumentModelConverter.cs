using System.Text.Json;
using System.Text.Json.Serialization;

namespace De.Amaic.Shared.DocumentModels
{
    public class DocumentModelConverter : JsonConverter<DocumentBase>
    {
        public override DocumentBase? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var jsonDocument = JsonDocument.ParseValue(ref reader);

            jsonDocument.RootElement.TryGetProperty("document_type", out var documentTypeElement);

            var documentType = documentTypeElement.GetString() ?? "unknown";

            var targetType = documentType switch
            {
                "invoice" => typeof(Invoice),
                "email" => typeof(Email),
                _ => typeof(Others)
            };

            return (DocumentBase?)JsonSerializer.Deserialize(jsonDocument.RootElement.GetRawText(), targetType, options);
        }

        public override void Write(Utf8JsonWriter writer, DocumentBase value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, (object)value, options);
        }
    }
}