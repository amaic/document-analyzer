namespace De.Amaic.Shared.Interfaces
{
    public interface IEmbeddingGeneratorService
    {
        Task GenerateEmbedding(string jsonFilePath, CancellationToken cancellationToken);
    }
}