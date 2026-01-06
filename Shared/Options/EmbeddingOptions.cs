namespace De.Amaic.Shared.Options
{
    public class EmbeddingOptions
    {
        public const string SectionName = "Embedding";

        public string Model { get; set; } = "text-embedding-nomic-embed-text-v1.5@q8_0";

        public int Dimensions { get; set; } = 768;
    }
}