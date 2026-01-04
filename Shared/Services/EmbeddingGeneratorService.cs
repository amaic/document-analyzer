using De.Amaic.Shared.Interfaces;
using De.Amaic.Shared.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.VectorData;

namespace De.Amaic.Shared.Services
{
    public class EmbeddingGeneratorService(
        ILogger<EmbeddingGeneratorService> logger,
        IOptions<OpenAIOptions> openAIOptionsWrapper,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        VectorStore vectorStore
    ) : IEmbeddingGeneratorService
    {
        public async Task GenerateEmbedding(string jsonFilePath, CancellationToken cancellationToken)
        {
            logger.LogDebug(LogMessages.Info.EnteringMethod, nameof(GenerateEmbedding));

            if (File.Exists(jsonFilePath) == false) throw new FileNotFoundException(jsonFilePath);

            var embeddingOptions = openAIOptionsWrapper.Value.Embedding;

            var input = await File.ReadAllTextAsync(jsonFilePath, cancellationToken);

            var embedding = await embeddingGenerator.GenerateAsync(input, cancellationToken: cancellationToken);

            if (embedding.Dimensions != embeddingOptions.Dimension)
            {
                throw new InvalidOperationException($"Generated embedding dimension {embedding.Dimensions} does not match expected dimension {embeddingOptions.Dimension}.");
            }

            var test = await vectorStore.CollectionExistsAsync("test", cancellationToken);

        }

    }
}