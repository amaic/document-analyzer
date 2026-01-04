namespace De.Amaic.Shared.Options
{
    public class QdrantOptions
    {
        public const string SectionName = "Qdrant";

        public Uri Host { get; set; } = new("http://localhost:6334");

        public int GrpcTimeoutInSeconds { get; set; } = 3;

        public string CollectionName { get; set; } = "AmaicDocuments";
    }
}