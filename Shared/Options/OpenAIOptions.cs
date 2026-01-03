namespace De.Amaic.Shared.Options
{
    public sealed class OpenAIOptions
    {
        public const string SectionName = "OpenAI";

        public string BaseUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;

        public int NetworkTimeoutInSeconds { get; set; } = 120;

        public OcrOptions Ocr { get; set; } = new();

        public InformationExtractionOptions InformationExtraction { get; set; } = new();

        public EmbeddingOptions Embedding { get; set; } = new();
    }
}