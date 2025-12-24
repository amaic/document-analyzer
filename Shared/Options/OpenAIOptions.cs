namespace De.Amaic.Shared.Options
{
    public sealed class OpenAIOptions
    {
        public const string SectionName = "OpenAI";

        public string BaseUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;

        public OcrOptions Ocr { get; set; } = new OcrOptions();

        public InformationExtractionOptions InformationExtraction { get; set; } = new InformationExtractionOptions();
    }
}