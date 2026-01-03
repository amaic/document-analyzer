using System.Diagnostics;

namespace De.Amaic.Shared
{
    public static class Globals
    {
        public const string HttpClientFactory_OpenAIClient = "OpenAIClient";

        public const string ChatClientKey_Ocr = "Ocr";
        public const string ChatClientKey_InformationExtraction = "InformationExtraction";
        public const string EmbeddingGeneratorKey = "Embedding";

        public const string TracerProviderSourceName = "De.Amaic.Shared";
        public static readonly ActivitySource TracerProviderSource = new(TracerProviderSourceName);

        public const string TracerProviderSourceName_Pdf = "De.Amaic.Shared.Services.Pdf";        
        public static readonly ActivitySource TracerProviderSource_Pdf = new(TracerProviderSourceName_Pdf);
    }
}